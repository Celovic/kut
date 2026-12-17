using Kut.Combat;
using UnityEngine;
using UnityEngine.AI;

namespace Kut.AI
{
    /// <summary>
    /// DÃ¼ÅŸman davranÄ±ÅŸÄ±: BoÅŸta â†’ Kovala â†’ (bilet yoksa) Ã‡evrele â†’ UyarÄ± â†’ SaldÄ±rÄ± â†’ Toparlan.
    /// Darbe sarsÄ±lmayÄ± kÄ±rarsa Sendele; can bitince Ã–l. NavMeshAgent varsa yol bulur, yoksa dÃ¼z yÃ¼rÃ¼r.
    /// </summary>
    [RequireComponent(typeof(Health))]
    public sealed class EnemyBrain : MonoBehaviour, IStaggerable
    {
        public enum State { Idle, Chase, Circle, Telegraph, Attack, Recover, Stagger, Grabbed, Dead }

        public EnemyData Data;
        public LayerMask HitMask = ~0;

        public State Current { get; private set; }
        public Health Health => _health;
        /// <summary>UyarÄ± anÄ±nda gÃ¶rsel (gÃ¶z parlamasÄ± vb.) iÃ§in.</summary>
        public event System.Action<EnemyBrain> Telegraphing;

        Health _health;
        NavMeshAgent _agent;
        Hitbox _hitbox;
        EnemyDirector _dir;
        AttackData _attack;
        float _stateTime, _nextAttackAt;
        bool _hitSwingStarted;

        void Awake()
        {
            _health = GetComponent<Health>();
            _agent = GetComponent<NavMeshAgent>();
            if (_agent != null) _agent.updateRotation = false;   // dÃ¶nÃ¼ÅŸÃ¼ biz yÃ¶netiriz (hedefe bakma)
            _hitbox = new Hitbox(HitMask);
            if (Data != null)
            {
                _health.Max = Data.MaxHealth; _health.MaxPoise = Data.MaxPoise; _health.ResetFull();
                if (_agent != null) _agent.speed = Data.MoveSpeed;
            }
            _health.Staggered += OnStaggered;
            _health.Died += OnDied;
        }

        void OnEnable()
        {
            _dir = EnemyDirector.Instance;
            _dir?.Register(this);
        }

        void OnDisable() => _dir?.Unregister(this);

        void Update()
        {
            if (Current == State.Dead || Data == null || _dir == null || _dir.Player == null) return;
            EnsureOnNavMesh();
            float dt = Time.deltaTime, now = Time.time;
            _stateTime += dt;
            Vector3 toPlayer = _dir.Player.position - transform.position; toPlayer.y = 0f;
            float dist = toPlayer.magnitude;

            switch (Current)
            {
                case State.Idle:
                    if (dist <= Data.AggroRange) Enter(State.Chase);
                    break;

                case State.Chase:
                case State.Circle:
                    if (dist <= Data.AttackRange * 1.5f && now >= _nextAttackAt &&
                        _dir.Tickets.TryAcquire(this, Data.TicketCost, now, Data.AttackCooldown))
                    {
                        if (dist <= Data.AttackRange) { BeginTelegraph(); break; }
                        MoveTo(_dir.Player.position, Data.MoveSpeed);       // bilet var: yaklaÅŸ
                        break;
                    }
                    if (_dir.Tickets.Holds(this)) { MoveTo(_dir.Player.position, Data.MoveSpeed); break; }
                    // Bilet yok: oyuncunun etrafÄ±nda kendi yerine git
                    if (dist > Data.CircleRadius * 1.6f) { Current = State.Chase; MoveTo(_dir.Player.position, Data.MoveSpeed); }
                    else { Current = State.Circle; MoveTo(_dir.CircleSlot(this, Data.CircleRadius), Data.CircleSpeed); }
                    Face(toPlayer, 360f, dt);
                    break;

                case State.Telegraph:
                    Stop();
                    Face(toPlayer, 540f, dt);                      // uyarÄ± sÄ±rasÄ±nda hedef al
                    if (_stateTime >= Data.Telegraph) { Enter(State.Attack); _hitSwingStarted = false; }
                    break;

                case State.Attack:
                    RunAttack(dt);
                    break;

                case State.Recover:
                    if (_stateTime >= _attack.Recovery) Enter(State.Chase);
                    break;

                case State.Stagger:
                    if (_stateTime >= _staggerFor) Enter(State.Chase);
                    break;
            }
        }

        void BeginTelegraph()
        {
            Stop();
            _attack = Data.Attacks != null && Data.Attacks.Length > 0
                ? Data.Attacks[Random.Range(0, Data.Attacks.Length)] : null;
            if (_attack == null) { ReleaseTicket(); return; }
            Enter(State.Telegraph);
            Telegraphing?.Invoke(this);
        }

        void RunAttack(float dt)
        {
            var a = _attack;
            if (_stateTime < a.Startup)
            {
                if (a.Startup > 0f) Step(transform.forward * a.Lunge * dt / a.Startup);
                return;
            }
            if (_stateTime < a.ActiveEnd)
            {
                if (!_hitSwingStarted) { _hitbox.BeginSwing(); _hitSwingStarted = true; }
                if (_hitbox.Sweep(transform, a, 1f, Team.Enemy) > 0) Hitstop.Request(a.Hitstop * 0.5f);
                return;
            }
            ReleaseTicket();
            _nextAttackAt = Time.time + Data.AttackCooldown;
            Enter(State.Recover);
        }

        float _staggerFor;

        /// <summary>Savuşturma: saldırıyı kes ve uzun sendele (oyuncuya karşı saldırı fırsatı).</summary>
        public void ForceStagger(float duration)
        {
            if (Current == State.Dead) return;
            ReleaseTicket();
            Enter(State.Stagger);
            _staggerFor = duration;
        }

        void OnStaggered(DamageInfo info)
        {
            if (Current == State.Dead) return;
            bool armored = Data != null && Data.SuperArmorWhileAttacking && Current == State.Attack;
            if (armored) return;
            ReleaseTicket();
            Enter(State.Stagger);
            _staggerFor = Data.StaggerTime;
            Step(info.Direction * info.Knockback * 0.3f);
        }

        void OnDied(DamageInfo info)
        {
            Stop();
            Enter(State.Dead);
            if (_agent != null) _agent.enabled = false;
            if (_dir == null) _dir = EnemyDirector.Instance;
            _dir?.ReportKill(this, info);
        }

        void ReleaseTicket() => _dir?.Tickets.Release(this, Time.time);

        /// <summary>Yeniden doÄŸ (havuzdan tekrar kullanÄ±m / deneme sahnesi).</summary>
        public void Revive()
        {
            _health.ResetFull();
            if (_agent != null) { _agent.enabled = true; _agent.Warp(transform.position); }
            _nextAttackAt = Time.time + 1f;
            Enter(State.Idle);
        }

        void Enter(State s) { Current = s; _stateTime = 0f; }


        // ---------- Yakalama / Bitirici ----------
        /// <summary>Bitirici için yakalanabilir mi: canı eşiğin altında ya da sendeliyor.</summary>
        public bool CanBeFinished =>
            Current != State.Dead && Current != State.Grabbed && Data != null && Data.Finisher != null &&
            (Current == State.Stagger || _health.Current <= _health.Max * Data.Finisher.HealthThreshold);

        public void BeginGrabbed()
        {
            ReleaseTicket();
            Stop();
            if (_agent != null) _agent.enabled = false;
            Enter(State.Grabbed);
        }

        /// <summary>QTE başarısız: düşman kurtulur ve kısa sendeler.</summary>
        public void ReleaseFromGrab()
        {
            if (Current != State.Grabbed) return;
            if (_agent != null) { _agent.enabled = true; _agent.Warp(transform.position); }
            Enter(State.Stagger);
            _staggerFor = 0.5f;
        }
        // ---------- Hareket ----------
        void MoveTo(Vector3 target, float speed)
        {
            if (_agent != null && _agent.isOnNavMesh)
            {
                _agent.speed = speed;
                _agent.isStopped = false;
                _agent.SetDestination(target);
            }
            else
            {
                Vector3 d = target - transform.position; d.y = 0f;
                if (d.sqrMagnitude > 0.04f) Step(d.normalized * speed * Time.deltaTime);
            }
        }

        float _navRetryAt;

        /// <summary>
        /// Ajan NavMesh yüklenmeden önce oluştuysa (sahne açılış sırası) yüzeye yerleştir.
        /// Bulunamazsa düz yürümeye devam eder; yarım saniyede bir yeniden dener.
        /// </summary>
        void EnsureOnNavMesh()
        {
            if (_agent == null || !_agent.enabled || _agent.isOnNavMesh || Time.time < _navRetryAt) return;
            _navRetryAt = Time.time + 0.5f;
            if (NavMesh.SamplePosition(transform.position, out var hit, 3f, NavMesh.AllAreas)) _agent.Warp(hit.position);
        }

        void Stop()
        {
            if (_agent != null && _agent.isOnNavMesh) _agent.isStopped = true;
        }

        void Step(Vector3 delta)
        {
            if (_agent != null && _agent.isOnNavMesh) _agent.Move(delta);
            else transform.position += delta;
        }

        void Face(Vector3 dir, float degPerSec, float dt)
        {
            if (dir.sqrMagnitude < 1e-4f) return;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), degPerSec * dt);
        }
    }
}

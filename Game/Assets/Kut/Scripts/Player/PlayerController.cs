using Kut.AI;
using Kut.Combat;
using Kut.Progression;
using Kut.Input;
using UnityEngine;

namespace Kut.Player
{
    /// <summary>
    /// Bars'ın hareket + dövüş durumu (03_OYNANIS §3–4): kameraya göre yürüme, zıplama, kaçış (dokunulmazlık kareli),
    /// kombolu saldırı, darbe alınca sendeleme, ölüm. Animasyonlar gelince Animator bu durumları izler.
    /// </summary>
    [RequireComponent(typeof(CharacterController), typeof(Health))]
    public sealed class PlayerController : MonoBehaviour, IGuard
    {
        public enum State { Locomotion, Attacking, Dodging, Blocking, Finishing, Stagger, Dead }

        [Header("Silah")]
        public WeaponData Weapon;
        [Range(1, 5)] public int WeaponLevel = 1;
        public LayerMask HitMask = ~0;

        [Header("Hareket")]
        public float RunSpeed = 6.5f;
        public float TurnSpeed = 900f;          // derece/sn
        public float AttackTurnSpeed = 360f;    // saldırının başında hedefe dönme
        public float Gravity = -25f;
        public float JumpHeight = 1.6f;

        [Header("Kaçış")]
        public float DodgeDistance = 4.5f;
        public float DodgeTime = 0.35f;
        public float DodgeIFrames = 0.25f;      // ilk bu kadar sn dokunulmaz
        public float DodgeCooldown = 0.15f;

        [Header("Blok / Savuşturma")]
        [Tooltip("Bloğa basıldıktan sonraki bu süre içinde gelen vuruş savuşturulur.")]
        public float ParryWindow = 0.18f;
        [Tooltip("Ön tarafı koruma açısı (derece, toplam).")]
        public float BlockArc = 150f;
        public float BlockTurnSpeed = 240f;

        [Header("Yakalama / Bitirici")]
        public float GrabRange = 2.6f;
        [Tooltip("Önde yakalama açısı (derece, toplam).")]
        public float GrabArc = 140f;

        [Header("Sendeleme")]
        public float StaggerTime = 0.4f;

        public State Current { get; private set; }
        public Vector3 Velocity => _velocity;
        public ComboRunner Combo => _combo;
        public FinisherRunner Finisher => _finisher;
        /// <summary>Şu an yakalanabilecek düşman (göstergede "YAKALA" ipucu için); yoksa null.</summary>
        public EnemyBrain GrabCandidate { get; private set; }

        CharacterController _cc;
        Health _health;
        KutInput _input;
        ComboRunner _combo;
        readonly FinisherRunner _finisher = new();
        EnemyBrain _grabbed;
        readonly Collider[] _grabBuf = new Collider[16];
        Hitbox _hitbox;
        Transform _cam;

        Vector3 _velocity;          // yalnız y ekseni + kaçış/itme
        Vector3 _dodgeDir;
        float _stateTime, _dodgeReadyAt;
        Vector3 _lastMoveDir = Vector3.forward;

        void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _health = GetComponent<Health>();
            _input = new KutInput();
            _combo = new ComboRunner(i => Weapon != null ? Weapon.Root(i) : null);
            _hitbox = new Hitbox(HitMask);

            _combo.AttackStarted += OnAttackStarted;
            _combo.ActiveStarted += _ => _hitbox.BeginSwing();
            _combo.AttackFinished += () => { if (Current == State.Attacking) Enter(State.Locomotion); };
            _health.Staggered += OnStaggered;
            _health.Died += _ => { _combo.Cancel(); Enter(State.Dead); };
            _health.Guard = this;
            _health.Guarded += OnGuarded;
            _finisher.Finished += OnFinisherEnded;
        }

        void Start() { _cam = Camera.main != null ? Camera.main.transform : null; }

        public void Revive()
        {
            _health.ResetFull();
            _combo.Cancel();
            _velocity = Vector3.zero;
            Enter(State.Locomotion);
        }

        void OnDestroy() => _input?.Dispose();

        void Update()
        {
            float dt = Time.deltaTime;
            _stateTime += dt;
            Hitstop.Tick();
            if (Current == State.Dead) { ApplyGravity(dt); return; }
            if (Current == State.Finishing) { RunFinisher(); ApplyGravity(dt); return; }

            Vector3 wish = CameraRelative(_input.MoveVector);
            if (wish.sqrMagnitude > 0.01f) _lastMoveDir = wish.normalized;

            // Girişler
            GrabCandidate = (Current == State.Locomotion || Current == State.Attacking) ? FindGrabTarget() : null;
            if (_input.Grab.WasPressedThisFrame() && GrabCandidate != null && (Current == State.Locomotion || _combo.CanDodgeCancel)) { StartFinisher(GrabCandidate); return; }
            if (_input.Dodge.WasPressedThisFrame() && CanDodge()) StartDodge(wish);
            if (_input.Block.IsPressed() && CanBlock()) { _combo.Cancel(); Enter(State.Blocking); }
            if (_input.Light.WasPressedThisFrame()) _combo.Press(AttackInput.Light);
            if (_input.Heavy.WasPressedThisFrame()) _combo.Press(AttackInput.Heavy);
            if (_input.Jump.WasPressedThisFrame() && Current == State.Locomotion && _cc.isGrounded)
                _velocity.y = Mathf.Sqrt(-2f * Gravity * JumpHeight);

            if (Current != State.Dodging && Current != State.Stagger) _combo.Tick(dt);

            switch (Current)
            {
                case State.Locomotion: Locomote(wish, dt); break;
                case State.Attacking:  Attack(wish, dt); break;
                case State.Dodging:    Dodge(dt); break;
                case State.Stagger:    if (_stateTime >= StaggerTime) Enter(State.Locomotion); break;
                case State.Blocking:
                    if (!_input.Block.IsPressed()) Enter(State.Locomotion);
                    else if (wish.sqrMagnitude > 0.01f) Face(wish, BlockTurnSpeed, dt);
                    break;
            }
            ApplyGravity(dt);
        }

        // ---------- Durumlar ----------
        void Enter(State s)
        {
            if (Current == State.Dodging) _health.Invulnerable = false;
            Current = s; _stateTime = 0f;
        }

        void Locomote(Vector3 wish, float dt)
        {
            _cc.Move(wish * RunSpeed * dt);
            if (wish.sqrMagnitude > 0.01f) Face(wish, TurnSpeed, dt);
        }

        void OnAttackStarted(AttackData a)
        {
            Enter(State.Attacking);
            _lungeLeft = a.Lunge;
        }

        float _lungeLeft;

        void Attack(Vector3 wish, float dt)
        {
            var a = _combo.Current;
            if (a == null) return;

            if (_combo.CurrentPhase == ComboRunner.Phase.Startup)
            {
                if (wish.sqrMagnitude > 0.01f) Face(wish, AttackTurnSpeed, dt);
                float step = a.Startup > 0f ? a.Lunge * dt / a.Startup : _lungeLeft;
                step = Mathf.Min(step, _lungeLeft); _lungeLeft -= step;
                _cc.Move(transform.forward * step);
            }
            else if (_combo.CurrentPhase == ComboRunner.Phase.Active)
            {
                int hits = _hitbox.Sweep(transform, a, Weapon.DamageMultiplier(WeaponLevel), Team.Player);
                if (hits > 0) Hitstop.Request(a.Hitstop);
            }
        }

        bool CanDodge() =>
            Time.time >= _dodgeReadyAt &&
            (Current == State.Locomotion || (Current == State.Attacking && _combo.CanDodgeCancel));

        void StartDodge(Vector3 wish)
        {
            _combo.Cancel();
            _dodgeDir = wish.sqrMagnitude > 0.01f ? wish.normalized : -transform.forward;   // yönsüz: geri sekme
            if (wish.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(_dodgeDir);
            Enter(State.Dodging);
            _health.Invulnerable = true;
        }

        void Dodge(float dt)
        {
            if (_stateTime >= DodgeIFrames) _health.Invulnerable = false;
            // Hızlı başla, yavaşla (ease-out)
            float t0 = Mathf.Clamp01((_stateTime - dt) / DodgeTime), t1 = Mathf.Clamp01(_stateTime / DodgeTime);
            float d = (EaseOut(t1) - EaseOut(t0)) * DodgeDistance;
            _cc.Move(_dodgeDir * d);
            if (_stateTime >= DodgeTime) { Enter(State.Locomotion); _dodgeReadyAt = Time.time + DodgeCooldown; }
        }

        static float EaseOut(float t) => 1f - (1f - t) * (1f - t);

        void OnStaggered(DamageInfo info)
        {
            if (Current == State.Dodging || Current == State.Dead) return;
            _combo.Cancel();
            Enter(State.Stagger);
            _cc.Move(info.Direction * Mathf.Min(info.Knockback, 2f) * 0.25f);
        }



        // ---------- Yakalama / Bitirici ----------
        EnemyBrain FindGrabTarget()
        {
            int n = Physics.OverlapSphereNonAlloc(transform.position + Vector3.up, GrabRange, _grabBuf, HitMask, QueryTriggerInteraction.Ignore);
            EnemyBrain best = null; float bestD = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var e = _grabBuf[i].GetComponentInParent<EnemyBrain>();
                if (e == null || !e.CanBeFinished) continue;
                Vector3 to = e.transform.position - transform.position; to.y = 0f;
                if (Vector3.Angle(transform.forward, to) > GrabArc * 0.5f && to.magnitude > 1.2f) continue;
                float d = to.sqrMagnitude;
                if (d < bestD) { bestD = d; best = e; }
            }
            return best;
        }

        void StartFinisher(EnemyBrain e)
        {
            _combo.Cancel();
            _grabbed = e;
            Vector3 to = e.transform.position - transform.position; to.y = 0f;
            if (to.sqrMagnitude > 1e-4f) transform.rotation = Quaternion.LookRotation(to);
            e.BeginGrabbed();
            e.transform.SetPositionAndRotation(transform.position + transform.forward * 1.1f,
                                              Quaternion.LookRotation(-transform.forward));
            _health.Invulnerable = true;                         // bitiriş sırasında dokunulmaz
            Enter(State.Finishing);
            Time.timeScale = e.Data.Finisher.TimeScale;
            _finisher.Begin(e.Data.Finisher);
        }

        void RunFinisher()
        {
            if (_grabbed == null) { _finisher.Abort(); return; }
            if (_input.Light.WasPressedThisFrame()) _finisher.Press(QteButton.Light);
            else if (_input.Heavy.WasPressedThisFrame()) _finisher.Press(QteButton.Heavy);
            else if (_input.Dodge.WasPressedThisFrame()) _finisher.Press(QteButton.Dodge);
            else if (_input.Jump.WasPressedThisFrame()) _finisher.Press(QteButton.Jump);
            _finisher.Tick(Time.unscaledDeltaTime);              // QTE süresi gerçek zamanla
        }

        void OnFinisherEnded(FinisherRunner.Result r)
        {
            Time.timeScale = 1f;
            _health.Invulnerable = false;
            var e = _grabbed; _grabbed = null;
            if (e == null) { Enter(State.Locomotion); return; }
            var d = e.Data.Finisher;
            if (r == FinisherRunner.Result.Success)
            {
                e.Health.TakeDamage(new DamageInfo
                {
                    Amount = e.Health.Max * 10f, GoreChance = 1f, Direction = transform.forward,
                    Point = e.transform.position + Vector3.up * 1.6f, Source = gameObject, SourceTeam = Team.Player
                });
                _health.Heal(d.HealPlayer);
                KutWallet.Add(d.BonusKut);
                Hitstop.Request(0.15f);
                Enter(State.Locomotion);
            }
            else
            {
                e.ReleaseFromGrab();
                Enter(State.Stagger);                              // düşman silkelenip kurtuldu
            }
        }
        // ---------- Blok / Savuşturma ----------
        bool CanBlock() =>
            Current == State.Locomotion || (Current == State.Attacking && _combo.CanDodgeCancel);

        /// <summary>Health her vuruşta sorar: önden gelen vuruş blokta mı, savuşturma penceresinde mi?</summary>
        public GuardResult Check(in DamageInfo info)
        {
            if (Current != State.Blocking) return GuardResult.None;
            Vector3 toAttacker = -info.Direction; toAttacker.y = 0f;
            if (Vector3.Angle(transform.forward, toAttacker) > BlockArc * 0.5f) return GuardResult.None;   // arkadan
            return _stateTime <= ParryWindow ? GuardResult.Parried : GuardResult.Blocked;
        }

        public event System.Action<GuardResult> GuardedHit;

        void OnGuarded(DamageInfo info, GuardResult r)
        {
            if (r == GuardResult.Parried) Hitstop.Request(0.12f);
            else _cc.Move(info.Direction * Mathf.Min(info.Knockback, 2f) * 0.15f);
            GuardedHit?.Invoke(r);
        }
        // ---------- Yardımcılar ----------
        void ApplyGravity(float dt)
        {
            if (_cc.isGrounded && _velocity.y < 0f) _velocity.y = -2f;
            _velocity.y += Gravity * dt;
            _cc.Move(new Vector3(0f, _velocity.y * dt, 0f));
        }

        Vector3 CameraRelative(Vector2 v)
        {
            if (v == Vector2.zero) return Vector3.zero;
            Vector3 f = _cam != null ? _cam.forward : Vector3.forward;
            Vector3 r = _cam != null ? _cam.right : Vector3.right;
            f.y = 0f; r.y = 0f; f.Normalize(); r.Normalize();
            return f * v.y + r * v.x;
        }

        void Face(Vector3 dir, float speed, float dt)
        {
            dir.y = 0f;
            if (dir.sqrMagnitude < 1e-4f) return;
            var target = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, speed * dt);
        }

#if UNITY_EDITOR
        void OnDrawGizmosSelected()
        {
            var a = _combo?.Current;
            if (a == null) return;
            Gizmos.color = _combo.CurrentPhase == ComboRunner.Phase.Active ? Color.red : Color.yellow;
            Gizmos.DrawWireSphere(transform.TransformPoint(a.HitboxOffset), a.HitboxRadius);
        }
#endif
    }
}

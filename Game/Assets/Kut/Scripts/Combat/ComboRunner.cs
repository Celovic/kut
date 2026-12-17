using System;

namespace Kut.Combat
{
    /// <summary>
    /// Kombo zamanlayıcısı (Unity'den bağımsız, test edilebilir).
    /// Saldırı sırasında basılan tuş kuyruğa alınır ve toparlanma (recovery) başında bir sonraki hamleye geçilir.
    /// Boştayken basılan tuş BufferTime kadar saklanır.
    /// </summary>
    public sealed class ComboRunner
    {
        public const float BufferTime = 0.25f;

        public enum Phase { Idle, Startup, Active, Recovery }

        public AttackData Current { get; private set; }
        public float Time { get; private set; }          // mevcut saldırının başından beri
        public Phase CurrentPhase { get; private set; }
        public int ChainIndex { get; private set; }      // kombodaki kaçıncı vuruş (0'dan)

        public event Action<AttackData> AttackStarted;
        public event Action<AttackData> ActiveStarted;
        public event Action<AttackData> ActiveEnded;
        public event Action AttackFinished;

        Func<AttackInput, AttackData> _rootProvider;
        AttackInput _queued;
        float _queuedAge;

        public ComboRunner(Func<AttackInput, AttackData> rootProvider) => _rootProvider = rootProvider;

        public void SetRootProvider(Func<AttackInput, AttackData> p) => _rootProvider = p;

        public bool IsAttacking => CurrentPhase != Phase.Idle;

        /// <summary>Kaçışla iptal edilebilir mi?</summary>
        public bool CanDodgeCancel => !IsAttacking || Time >= Current.DodgeCancelAfter;

        public void Press(AttackInput input)
        {
            if (input == AttackInput.None) return;
            _queued = input;
            _queuedAge = 0f;
        }

        /// <summary>Saldırıyı dışarıdan kes (kaçış, darbe alma).</summary>
        public void Cancel()
        {
            bool was = IsAttacking;
            Current = null; CurrentPhase = Phase.Idle; Time = 0f; ChainIndex = 0;
            _queued = AttackInput.None;
            if (was) AttackFinished?.Invoke();
        }

        public void Tick(float dt)
        {
            if (!IsAttacking)
            {
                if (_queued != AttackInput.None)
                {
                    _queuedAge += dt;
                    var root = _rootProvider?.Invoke(_queued);
                    if (root != null) { ChainIndex = 0; Begin(root); return; }
                    if (_queuedAge > BufferTime) _queued = AttackInput.None;
                }
                return;
            }

            Time += dt;
            var a = Current;

            if (CurrentPhase == Phase.Startup && Time >= a.ActiveStart)
            {
                CurrentPhase = Phase.Active;
                ActiveStarted?.Invoke(a);
            }
            if (CurrentPhase == Phase.Active && Time >= a.ActiveEnd)
            {
                CurrentPhase = Phase.Recovery;
                ActiveEnded?.Invoke(a);
            }
            if (CurrentPhase == Phase.Recovery)
            {
                if (_queued != AttackInput.None)
                {
                    var next = a.Next(_queued);
                    if (next != null) { ChainIndex++; Begin(next); return; }
                }
                if (Time >= a.Duration)
                {
                    var leftover = _queued;
                    Current = null; CurrentPhase = Phase.Idle; Time = 0f; ChainIndex = 0;
                    _queued = AttackInput.None;
                    AttackFinished?.Invoke();
                    // Zincir yoksa tuş yeni kombo başlatır (kuyruğu tekrar kur).
                    if (leftover != AttackInput.None) { _queued = leftover; _queuedAge = 0f; }
                }
            }
        }

        void Begin(AttackData a)
        {
            Current = a; Time = 0f; CurrentPhase = Phase.Startup;
            _queued = AttackInput.None;
            AttackStarted?.Invoke(a);
            if (a.Startup <= 0f) { CurrentPhase = Phase.Active; ActiveStarted?.Invoke(a); }
        }
    }
}

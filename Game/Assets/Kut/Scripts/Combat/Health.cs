using System;
using UnityEngine;

namespace Kut.Combat
{
    /// <summary>Can + sarsılma (poise). Sarsılma tükenince hedef sendeler (Staggered olayı).</summary>
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField] Team _team = Team.Enemy;
        [Min(1)] public float Max = 100f;
        [Min(0)] public float MaxPoise = 30f;
        [Tooltip("Sarsılmanın tamamen dolma süresi (sn).")]
        [Min(0.1f)] public float PoiseRegenTime = 2f;

        public float Current { get; private set; }
        public float Poise { get; private set; }
        public bool Invulnerable { get; set; }
        public void SetTeam(Team t) => _team = t;
        public Team Team => _team;
        public bool IsDead => Current <= 0f;

        public event Action<DamageInfo> Damaged;
        public event Action<DamageInfo> Staggered;
        public event Action<DamageInfo> Died;
        /// <summary>Vuruş blok/savuşturma ile karşılandı.</summary>
        public event Action<DamageInfo, GuardResult> Guarded;

        /// <summary>Blokta canın ne kadarı yine de gider (sıyrık hasar).</summary>
        [Range(0f, 1f)] public float BlockChip = 0.1f;
        public IGuard Guard { get; set; }

        void Awake() { Current = Max; Poise = MaxPoise; }

        void Update()
        {
            if (Poise < MaxPoise && !IsDead)
                Poise = Mathf.Min(MaxPoise, Poise + MaxPoise / PoiseRegenTime * Time.deltaTime);
        }

        public bool TakeDamage(in DamageInfo info)
        {
            if (IsDead || Invulnerable || info.SourceTeam == _team) return false;

            var g = Guard != null ? Guard.Check(info) : GuardResult.None;
            if (g != GuardResult.None)
            {
                if (g == GuardResult.Blocked) Current = Mathf.Max(1f, Current - info.Amount * BlockChip);   // blok öldürmez
                Guarded?.Invoke(info, g);
                if (g == GuardResult.Parried && info.Source != null)
                    info.Source.GetComponent<IStaggerable>()?.ForceStagger(1.0f);
                return false;
            }

            Current = Mathf.Max(0f, Current - info.Amount);
            Damaged?.Invoke(info);
            if (IsDead) { Died?.Invoke(info); return true; }

            Poise -= info.Poise;
            if (Poise <= 0f) { Poise = MaxPoise; Staggered?.Invoke(info); }
            return true;
        }

        public void Heal(float amount)
        {
            if (!IsDead) Current = Mathf.Min(Max, Current + amount);
        }

        public void ResetFull() { Current = Max; Poise = MaxPoise; }
    }
}

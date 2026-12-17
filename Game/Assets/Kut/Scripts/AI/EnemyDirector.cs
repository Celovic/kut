using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kut.AI
{
    /// <summary>Sahnedeki düşmanları koordine eder: oyuncu hedefi, saldırı biletleri, ölüm olayları.</summary>
    [DefaultExecutionOrder(-100)]   // düşmanlar kaydolmadan önce hazır olsun
    public sealed class EnemyDirector : MonoBehaviour
    {
        public Transform Player;
        [Tooltip("Aynı anda saldırabilecek bilet sayısı (zorluk).")]
        public int MaxAttackTokens = 2;

        public static EnemyDirector Instance { get; private set; }
        public AttackTickets Tickets { get; private set; }
        public IReadOnlyList<EnemyBrain> Enemies => _enemies;

        /// <summary>Bir düşman öldü (ödül, görev sayacı, kesme/koparma sistemi dinler).</summary>
        public static event Action<EnemyBrain, Combat.DamageInfo> EnemyKilled;

        readonly List<EnemyBrain> _enemies = new();

        void Awake()
        {
            Instance = this;
            Tickets = new AttackTickets(MaxAttackTokens);
            if (Player == null)
            {
                var p = GameObject.FindWithTag("Player");
                if (p != null) Player = p.transform;
            }
        }

        void OnDestroy() { if (Instance == this) Instance = null; }

        internal void Register(EnemyBrain e) { if (!_enemies.Contains(e)) _enemies.Add(e); }

        internal void Unregister(EnemyBrain e)
        {
            _enemies.Remove(e);
            Tickets.Forget(e);
        }

        internal void ReportKill(EnemyBrain e, in Combat.DamageInfo info)
        {
            Tickets.Forget(e);
            EnemyKilled?.Invoke(e, info);
        }

        /// <summary>Çevreleyen düşmanlara oyuncu etrafında eşit aralıklı yer ver (üst üste yığılmasınlar).</summary>
        public Vector3 CircleSlot(EnemyBrain e, float radius)
        {
            int idx = _enemies.IndexOf(e), n = Mathf.Max(1, _enemies.Count);
            float a = (idx + 0.5f) / n * Mathf.PI * 2f + Time.time * 0.15f;
            return Player.position + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * radius;
        }
    }
}

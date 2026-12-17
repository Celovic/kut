using System.Collections.Generic;
using UnityEngine;

namespace Kut.Combat
{
    /// <summary>
    /// Saldırının etkin anında küre taraması yapar; her hedefe saldırı başına bir kez vurur.
    /// Bellek ayırmaz (önceden ayrılmış diziler).
    /// </summary>
    public sealed class Hitbox
    {
        readonly Collider[] _buf = new Collider[24];
        readonly HashSet<IDamageable> _hitThisSwing = new();
        readonly LayerMask _mask;

        public Hitbox(LayerMask mask) => _mask = mask;

        public void BeginSwing() => _hitThisSwing.Clear();

        /// <returns>Bu karede vurulan hedef sayısı.</returns>
        public int Sweep(Transform owner, AttackData a, float damageMul, Team team)
        {
            Vector3 center = owner.TransformPoint(a.HitboxOffset);
            int n = Physics.OverlapSphereNonAlloc(center, a.HitboxRadius, _buf, _mask, QueryTriggerInteraction.Ignore);
            int hits = 0;
            for (int i = 0; i < n; i++)
            {
                var d = _buf[i].GetComponentInParent<IDamageable>();
                if (d == null || d.IsDead || d.Team == team || !_hitThisSwing.Add(d)) continue;
                var target = ((Component)d).transform;
                Vector3 dir = target.position - owner.position; dir.y = 0f;
                if (dir.sqrMagnitude < 1e-4f) dir = owner.forward;
                var info = new DamageInfo
                {
                    Amount = a.Damage * damageMul,
                    Poise = a.PoiseDamage,
                    Point = _buf[i].ClosestPoint(center),
                    Direction = dir.normalized,
                    Knockback = a.Knockback,
                    Launch = a.Launch,
                    GoreChance = a.GoreChance,
                    Source = owner.gameObject,
                    SourceTeam = team,
                };
                if (d.TakeDamage(info)) hits++;
            }
            return hits;
        }
    }
}

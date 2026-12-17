using Kut.Combat;
using NUnit.Framework;
using UnityEngine;

namespace Kut.Tests
{
    public class DamageTests
    {
        GameObject _go;
        Health _h;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("hedef");
            _h = _go.AddComponent<Health>();   // Awake edit mode'da çalışmaz -> ResetFull
            _h.Max = 100; _h.MaxPoise = 20; _h.ResetFull();
        }

        [TearDown] public void TearDown() => Object.DestroyImmediate(_go);

        static DamageInfo Hit(float dmg, float poise = 0, Team t = Team.Player) =>
            new DamageInfo { Amount = dmg, Poise = poise, SourceTeam = t };

        [Test]
        public void Damage_ReducesHealth_AndKills()
        {
            bool died = false; _h.Died += _ => died = true;
            Assert.IsTrue(_h.TakeDamage(Hit(40)));
            Assert.AreEqual(60, _h.Current, 1e-4);
            _h.TakeDamage(Hit(100));
            Assert.IsTrue(_h.IsDead); Assert.IsTrue(died);
            Assert.IsFalse(_h.TakeDamage(Hit(10)), "Ölü hedef tekrar vurulmamalı");
        }

        [Test]
        public void SameTeam_IsIgnored()
        {
            Assert.IsFalse(_h.TakeDamage(Hit(10, 0, Team.Enemy)));
            Assert.AreEqual(100, _h.Current, 1e-4);
        }

        [Test]
        public void Invulnerable_BlocksDamage()
        {
            _h.Invulnerable = true;
            Assert.IsFalse(_h.TakeDamage(Hit(10)));
        }

        [Test]
        public void PoiseBreak_TriggersStagger_AndResets()
        {
            int staggers = 0; _h.Staggered += _ => staggers++;
            _h.TakeDamage(Hit(1, 15));
            Assert.AreEqual(0, staggers);
            _h.TakeDamage(Hit(1, 10));
            Assert.AreEqual(1, staggers);
            Assert.AreEqual(_h.MaxPoise, _h.Poise, 1e-4);
        }

        [Test]
        public void WeaponLevel_Multiplier_Clamped()
        {
            var w = ScriptableObject.CreateInstance<WeaponData>();
            Assert.AreEqual(1f, w.DamageMultiplier(0));
            Assert.AreEqual(1.75f, w.DamageMultiplier(9));
            Object.DestroyImmediate(w);
        }
    }
}

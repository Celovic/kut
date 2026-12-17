using Kut.Combat;
using Kut.Progression;
using NUnit.Framework;
using UnityEngine;

namespace Kut.Tests
{
    public class GuardAndWalletTests
    {
        sealed class FixedGuard : IGuard
        {
            public GuardResult R;
            public GuardResult Check(in DamageInfo info) => R;
        }

        sealed class Staggerable : MonoBehaviour, IStaggerable
        {
            public int Count;
            public void ForceStagger(float d) => Count++;
        }

        GameObject _go, _attacker;
        Health _h;

        [SetUp]
        public void SetUp()
        {
            _go = new GameObject("oyuncu"); _h = _go.AddComponent<Health>();
            _h.SetTeam(Team.Player); _h.Max = 100; _h.ResetFull(); _h.BlockChip = 0.1f;
            _attacker = new GameObject("dusman");
            KutWallet.Set(0, 0);
        }

        [TearDown]
        public void TearDown() { Object.DestroyImmediate(_go); Object.DestroyImmediate(_attacker); }

        DamageInfo Hit(float dmg) => new DamageInfo { Amount = dmg, Poise = 50, SourceTeam = Team.Enemy, Source = _attacker };

        [Test]
        public void Block_TakesOnlyChip_NoStagger()
        {
            int staggers = 0; _h.Staggered += _ => staggers++;
            _h.Guard = new FixedGuard { R = GuardResult.Blocked };
            Assert.IsFalse(_h.TakeDamage(Hit(50)));
            Assert.AreEqual(95, _h.Current, 1e-4);
            Assert.AreEqual(0, staggers);
        }

        [Test]
        public void Block_NeverKills()
        {
            _h.Guard = new FixedGuard { R = GuardResult.Blocked };
            for (int i = 0; i < 100; i++) _h.TakeDamage(Hit(500));
            Assert.IsFalse(_h.IsDead);
        }

        [Test]
        public void Parry_NoDamage_StaggersAttacker()
        {
            var s = _attacker.AddComponent<Staggerable>();
            GuardResult seen = GuardResult.None; _h.Guarded += (_, r) => seen = r;
            _h.Guard = new FixedGuard { R = GuardResult.Parried };
            _h.TakeDamage(Hit(50));
            Assert.AreEqual(100, _h.Current, 1e-4);
            Assert.AreEqual(1, s.Count);
            Assert.AreEqual(GuardResult.Parried, seen);
        }

        [Test]
        public void Wallet_AddSpend()
        {
            int last = -1; System.Action<int> h = v => last = v;
            KutWallet.KutChanged += h;
            KutWallet.Add(30);
            Assert.AreEqual(30, last);
            Assert.IsFalse(KutWallet.TrySpend(31));
            Assert.IsTrue(KutWallet.TrySpend(30));
            Assert.AreEqual(0, KutWallet.Kut);
            KutWallet.KutChanged -= h;
        }

        [Test]
        public void Upgrade_CostsKut_AndAwakeningNeedsSkyIron()
        {
            var w = ScriptableObject.CreateInstance<WeaponData>();
            KutWallet.Set(500 + 1500 + 3500, 0);
            int lvl = 1;
            lvl = WeaponUpgrade.TryUpgrade(w, lvl); Assert.AreEqual(2, lvl);
            lvl = WeaponUpgrade.TryUpgrade(w, lvl); Assert.AreEqual(3, lvl);
            lvl = WeaponUpgrade.TryUpgrade(w, lvl); Assert.AreEqual(4, lvl);
            Assert.AreEqual(0, KutWallet.Kut);
            lvl = WeaponUpgrade.TryUpgrade(w, lvl); Assert.AreEqual(4, lvl, "Gök Demir yoksa Uyanış olmaz");
            KutWallet.AddSkyIron(1);
            lvl = WeaponUpgrade.TryUpgrade(w, lvl); Assert.AreEqual(5, lvl);
            Assert.AreEqual(5, WeaponUpgrade.TryUpgrade(w, lvl));
            Object.DestroyImmediate(w);
        }
    }
}

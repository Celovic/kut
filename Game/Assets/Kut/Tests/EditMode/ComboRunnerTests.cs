using System.Collections.Generic;
using Kut.Combat;
using NUnit.Framework;
using UnityEngine;

namespace Kut.Tests
{
    public class ComboRunnerTests
    {
        AttackData L1, L2, L3, H1, LH;
        WeaponData W;
        const float Dt = 1f / 60f;

        static AttackData Make(string n, float s = 0.1f, float a = 0.1f, float r = 0.2f)
        {
            var d = ScriptableObject.CreateInstance<AttackData>();
            d.name = n; d.Startup = s; d.Active = a; d.Recovery = r; d.DodgeCancelAfter = 0.15f;
            return d;
        }

        [SetUp]
        public void SetUp()
        {
            L1 = Make("L1"); L2 = Make("L2"); L3 = Make("L3"); H1 = Make("H1"); LH = Make("LH");
            L1.NextLight = L2; L2.NextLight = L3; L1.NextHeavy = LH;
            W = ScriptableObject.CreateInstance<WeaponData>();
            W.LightRoot = L1; W.HeavyRoot = H1;
        }

        [TearDown]
        public void TearDown()
        {
            foreach (var o in new Object[] { L1, L2, L3, H1, LH, W }) Object.DestroyImmediate(o);
        }

        static void Run(ComboRunner c, float seconds) { for (float t = 0; t < seconds; t += Dt) c.Tick(Dt); }

        [Test]
        public void Press_StartsRootAttack()
        {
            var c = new ComboRunner(W.Root);
            c.Press(AttackInput.Light); c.Tick(Dt);
            Assert.AreSame(L1, c.Current);
            Assert.AreEqual(ComboRunner.Phase.Startup, c.CurrentPhase);
        }

        [Test]
        public void Phases_FireEventsInOrder()
        {
            var log = new List<string>();
            var c = new ComboRunner(W.Root);
            c.AttackStarted += a => log.Add("start");
            c.ActiveStarted += a => log.Add("active");
            c.ActiveEnded += a => log.Add("end");
            c.AttackFinished += () => log.Add("finish");
            c.Press(AttackInput.Light);
            Run(c, 1f);
            CollectionAssert.AreEqual(new[] { "start", "active", "end", "finish" }, log);
            Assert.IsFalse(c.IsAttacking);
        }

        [Test]
        public void QueuedLight_ChainsAtRecovery_NotBefore()
        {
            var c = new ComboRunner(W.Root);
            c.Press(AttackInput.Light); c.Tick(Dt);
            c.Press(AttackInput.Light);               // startup sırasında basıldı
            Run(c, 0.15f);                            // hâlâ L1 (aktif)
            Assert.AreSame(L1, c.Current);
            Run(c, 0.1f);                             // toparlanma başladı -> L2
            Assert.AreSame(L2, c.Current);
            Assert.AreEqual(1, c.ChainIndex);
        }

        [Test]
        public void HeavyAfterLight_UsesBranch()
        {
            var c = new ComboRunner(W.Root);
            c.Press(AttackInput.Light); c.Tick(Dt);
            c.Press(AttackInput.Heavy);
            Run(c, 0.25f);
            Assert.AreSame(LH, c.Current);
        }

        [Test]
        public void EndOfChain_PressStartsNewCombo()
        {
            var c = new ComboRunner(W.Root);
            c.Press(AttackInput.Light); c.Tick(Dt);
            c.Press(AttackInput.Light); Run(c, 0.25f);     // L2
            c.Press(AttackInput.Light); Run(c, 0.25f);     // L3
            Assert.AreSame(L3, c.Current);
            c.Press(AttackInput.Light);                     // L3'ün devamı yok
            Run(c, 0.45f);
            Assert.AreSame(L1, c.Current, "Zincir bitince tuş yeni kombo başlatmalı");
            Assert.AreEqual(0, c.ChainIndex);
        }

        [Test]
        public void IdleBuffer_ExpiresWithoutRoot()
        {
            var c = new ComboRunner(i => null);
            c.Press(AttackInput.Light);
            Run(c, ComboRunner.BufferTime + 0.1f);
            c.SetRootProvider(W.Root);
            c.Tick(Dt);
            Assert.IsFalse(c.IsAttacking, "Süresi dolan tuş saldırı başlatmamalı");
        }

        [Test]
        public void DodgeCancel_OnlyAfterThreshold()
        {
            var c = new ComboRunner(W.Root);
            c.Press(AttackInput.Light); c.Tick(Dt);
            Assert.IsFalse(c.CanDodgeCancel);
            Run(c, 0.16f);
            Assert.IsTrue(c.CanDodgeCancel);
            c.Cancel();
            Assert.IsFalse(c.IsAttacking);
        }
    }
}

using System.Collections.Generic;
using Kut.Combat;
using NUnit.Framework;
using UnityEngine;

namespace Kut.Tests
{
    public class FinisherRunnerTests
    {
        FinisherData D;
        const float Dt = 1f / 60f;

        [SetUp]
        public void SetUp()
        {
            D = ScriptableObject.CreateInstance<FinisherData>();
            D.Sequence = new[] { QteButton.Light, QteButton.Heavy, QteButton.Heavy };
            D.TimePerPrompt = 1f; D.Gap = 0.2f;
        }

        [TearDown] public void TearDown() => Object.DestroyImmediate(D);

        static void Run(FinisherRunner r, float s) { for (float t = 0; t < s; t += Dt) r.Tick(Dt); }

        [Test]
        public void CorrectSequence_Succeeds()
        {
            var r = new FinisherRunner(); var prompts = new List<QteButton>();
            FinisherRunner.Result? res = null;
            r.Prompted += (_, b) => prompts.Add(b); r.Finished += x => res = x;
            r.Begin(D);
            r.Press(QteButton.Light); Run(r, 0.25f);
            r.Press(QteButton.Heavy); Run(r, 0.25f);
            r.Press(QteButton.Heavy);
            Assert.AreEqual(FinisherRunner.Result.Success, res);
            CollectionAssert.AreEqual(D.Sequence, prompts);
        }

        [Test]
        public void WrongButton_Fails()
        {
            var r = new FinisherRunner(); r.Begin(D);
            r.Press(QteButton.Heavy);
            Assert.AreEqual(FinisherRunner.Result.Failed, r.State);
        }

        [Test]
        public void Timeout_Fails()
        {
            var r = new FinisherRunner(); r.Begin(D);
            Run(r, 1.05f);
            Assert.AreEqual(FinisherRunner.Result.Failed, r.State);
        }

        [Test]
        public void PressDuringGap_IsIgnored_NotCounted()
        {
            var r = new FinisherRunner(); r.Begin(D);
            r.Press(QteButton.Light);
            Assert.IsTrue(r.InGap);
            r.Press(QteButton.Heavy);                 // boşlukta: sayılmaz, cezası da yok
            Assert.AreEqual(1, r.Index);
            Assert.IsTrue(r.IsRunning);
            Run(r, 0.25f);
            Assert.IsFalse(r.InGap);
            Assert.AreEqual(QteButton.Heavy, r.Expected);
        }
    }
}

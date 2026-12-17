using Kut.AI;
using NUnit.Framework;

namespace Kut.Tests
{
    public class AttackTicketsTests
    {
        readonly object A = new(), B = new(), C = new(), Big = new();

        [Test]
        public void LimitsConcurrentAttackers()
        {
            var t = new AttackTickets(2, 0f);
            Assert.IsTrue(t.TryAcquire(A, 1, 0f));
            Assert.IsTrue(t.TryAcquire(B, 1, 0f));
            Assert.IsFalse(t.TryAcquire(C, 1, 0f), "Üçüncü düşman beklemeli");
            Assert.AreEqual(2, t.Used);
        }

        [Test]
        public void HeavyEnemyCostsMore()
        {
            var t = new AttackTickets(2, 0f);
            Assert.IsTrue(t.TryAcquire(A, 1, 0f));
            Assert.IsFalse(t.TryAcquire(Big, 2, 0f));
            t.Release(A, 0f);
            Assert.IsTrue(t.TryAcquire(Big, 2, 0f));
        }

        [Test]
        public void ReissueDelay_AfterRelease()
        {
            var t = new AttackTickets(1, 0.5f);
            t.TryAcquire(A, 1, 0f);
            t.Release(A, 1f);
            Assert.IsFalse(t.TryAcquire(B, 1, 1.2f));
            Assert.IsTrue(t.TryAcquire(B, 1, 1.6f));
        }

        [Test]
        public void PersonalCooldown_PreventsSpam()
        {
            var t = new AttackTickets(3, 0f);
            t.TryAcquire(A, 1, 0f);
            t.Release(A, 1f);
            Assert.IsFalse(t.TryAcquire(A, 1, 1.5f, 1.2f));
            Assert.IsTrue(t.TryAcquire(A, 1, 2.3f, 1.2f));
        }

        [Test]
        public void Acquire_IsIdempotent_AndForgetFrees()
        {
            var t = new AttackTickets(1, 0f);
            Assert.IsTrue(t.TryAcquire(A, 1, 0f));
            Assert.IsTrue(t.TryAcquire(A, 1, 0f));
            Assert.AreEqual(1, t.Used);
            t.Forget(A);
            Assert.AreEqual(0, t.Used);
            Assert.IsTrue(t.TryAcquire(B, 1, 0f));
        }
    }
}

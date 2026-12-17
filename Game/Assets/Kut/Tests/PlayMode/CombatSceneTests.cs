using System.Collections;
using System.Linq;
using Kut.AI;
using Kut.Combat;
using Kut.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Kut.Tests
{
    /// <summary>Dövüş deneme sahnesinin duman testi: düşmanlar yaklaşıp saldırıyor mu, ölüm kesme/koparmayı tetikliyor mu.</summary>
    public class CombatSceneTests
    {
        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("CombatTest");
            yield return null;
        }

        [UnityTest]
        public IEnumerator Enemies_ApproachAndHurtPlayer()
        {
            var player = Object.FindFirstObjectByType<PlayerController>();
            var hp = player.GetComponent<Health>();
            float start = hp.Current;
            var enemies = Object.FindObjectsByType<EnemyBrain>(FindObjectsSortMode.None);
            float startDist = enemies.Min(e => Vector3.Distance(e.transform.position, player.transform.position));

            float t = 0f;
            while (t < 12f && hp.Current >= start) { t += Time.deltaTime; yield return null; }

            float dist = enemies.Min(e => Vector3.Distance(e.transform.position, player.transform.position));
            Assert.Less(dist, startDist, "Düşmanlar oyuncuya yaklaşmalı");
            Assert.Less(hp.Current, start, "Düşmanlar 12 sn içinde oyuncuya vurmalı");
            Assert.LessOrEqual(EnemyDirector.Instance.Tickets.Used, 2, "Aynı anda en fazla 2 bilet");
        }

        [UnityTest]
        public IEnumerator Kill_TriggersGoreAndRespawn()
        {
            var e = Object.FindFirstObjectByType<EnemyBrain>();
            var info = new DamageInfo { Amount = 9999, GoreChance = 1f, Direction = Vector3.forward, SourceTeam = Team.Player };
            Assert.IsTrue(e.Health.TakeDamage(info));
            Assert.AreEqual(EnemyBrain.State.Dead, e.Current);
            yield return null;
            var gore = Object.FindFirstObjectByType<Kut.Gore.GoreSystem>();
            Assert.AreEqual(1, gore.BleedCount, "Ölüm olayı kesme sistemine ulaşmalı");
            bool severed = gore.ActiveParts > 0;
            Assert.IsTrue(severed, "Ölümcül vuruşta bir uzuv kopmalı");

            float t = 0f;
            while (t < 6f && e.Current == EnemyBrain.State.Dead) { t += Time.deltaTime; yield return null; }
            Assert.AreNotEqual(EnemyBrain.State.Dead, e.Current, "Deneme sahnesinde düşman yeniden doğmalı");
            Assert.AreEqual(e.Health.Max, e.Health.Current);
        }
    }
}

namespace Kut.Tests
{
    public class KutRewardTests
    {
        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return SceneManager.LoadSceneAsync("CombatTest");
            yield return null;
        }

        [UnityTest]
        public IEnumerator Kill_DropsKut_CollectedByPlayer()
        {
            Kut.Progression.KutWallet.Set(0, 0);
            var e = Object.FindFirstObjectByType<EnemyBrain>();
            e.Health.TakeDamage(new DamageInfo { Amount = 9999, Direction = Vector3.forward, SourceTeam = Team.Player });
            float t = 0f;
            while (t < 5f && Kut.Progression.KutWallet.Kut < e.Data.KutReward) { t += Time.deltaTime; yield return null; }
            Assert.GreaterOrEqual(Kut.Progression.KutWallet.Kut, e.Data.KutReward, "Küreler oyuncuya uçup toplanmalı");
        }
    }
}

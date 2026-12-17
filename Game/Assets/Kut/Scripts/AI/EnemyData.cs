using Kut.Combat;
using UnityEngine;

namespace Kut.AI
{
    /// <summary>Düşman türü verisi (Körmös piyade, Tepegöz vb.).</summary>
    [CreateAssetMenu(menuName = "KUT/Dusman", fileName = "Dusman")]
    public sealed class EnemyData : ScriptableObject
    {
        public string DisplayName = "Körmös";

        [Header("Can")]
        public float MaxHealth = 60f;
        public float MaxPoise = 20f;
        [Tooltip("Ölünce oyuncuya verilen Kut.")]
        public int KutReward = 25;

        [Header("Hareket")]
        public float MoveSpeed = 3.2f;
        public float CircleSpeed = 1.6f;
        [Tooltip("Bilet beklerken oyuncudan uzaklık.")]
        public float CircleRadius = 4f;
        public float AggroRange = 18f;

        [Header("Saldırı")]
        public AttackData[] Attacks;
        [Tooltip("Saldırıya başlama mesafesi.")]
        public float AttackRange = 2f;
        [Tooltip("Bilet maliyeti (ağır düşman = 2).")]
        public int TicketCost = 1;
        public float AttackCooldown = 1.5f;
        [Tooltip("Saldırı öncesi uyarı (göz parlaması, kükreme) süresi — oyuncuya kaçış şansı.")]
        public float Telegraph = 0.35f;

        [Header("Tepki")]
        public float StaggerTime = 0.6f;
        [Tooltip("Sendelemeye dirençli mi (zırhlı / boss).")]
        public bool SuperArmorWhileAttacking;

        [Header("Kalkan (önden blok)")]
        public bool ShieldFront;
        [Tooltip("Kalkanın koruduğu ön açı (derece, toplam).")]
        public float ShieldArc = 120f;
        [Tooltip("Bu sarsma gücü ve üstündeki vuruş kalkanı kırar (ağır saldırı).")]
        public float ShieldBreakPoise = 20f;

        [Header("Uzaktan saldırı")]
        public bool Ranged;
        [Tooltip("Okçunun durmak istediği mesafe.")]
        public float PreferredRange = 9f;
        public float ProjectileSpeed = 16f;

        [Header("Görünüm")]
        [Tooltip("Yer tutucu boyut çarpanı (dev düşmanlar).")]
        public float Scale = 1f;

        [Header("Bitirici")]
        [Tooltip("Boşsa bu düşman yakalanamaz (ör. boss ayrı sahneyle biter).")]
        public FinisherData Finisher;
    }
}

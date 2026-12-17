using UnityEngine;

namespace Kut.Combat
{
    public enum QteButton { Light, Heavy, Dodge, Jump }

    /// <summary>
    /// Bitirici hamle (03_OYNANIS §4.11): yakalanan düşmana tuş sırası (QTE). Başarı: vahşi bitiriş + ödül.
    /// Örn. Körmös: "Kafa Koparma" — HAFİF, AĞIR, AĞIR.
    /// </summary>
    [CreateAssetMenu(menuName = "KUT/Bitirici", fileName = "Bitirici")]
    public sealed class FinisherData : ScriptableObject
    {
        public string DisplayName = "Kafa Koparma";
        public QteButton[] Sequence = { QteButton.Light, QteButton.Heavy, QteButton.Heavy };
        [Tooltip("Her tuş için süre (sn).")]
        public float TimePerPrompt = 1.1f;
        [Tooltip("Tuşlar arası animasyon payı (sn).")]
        public float Gap = 0.25f;
        [Tooltip("Düşman canı bu oranın altındaysa yakalanabilir (sendeleyen düşman her zaman yakalanabilir).")]
        [Range(0f, 1f)] public float HealthThreshold = 0.3f;
        [Tooltip("Başarıda ek Kut.")]
        public int BonusKut = 20;
        [Tooltip("Başarıda oyuncuya can.")]
        public float HealPlayer = 15f;
        [Tooltip("Bitiriş sırasında zaman ölçeği (sinematik yavaşlama).")]
        [Range(0.2f, 1f)] public float TimeScale = 0.75f;
    }
}

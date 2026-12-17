using UnityEngine;

namespace Kut.Combat
{
    /// <summary>Tek bir saldırı hamlesinin verisi (03_OYNANIS §4). Kombolar Next* alanlarıyla zincirlenir.</summary>
    [CreateAssetMenu(menuName = "KUT/Saldiri", fileName = "Saldiri")]
    public sealed class AttackData : ScriptableObject
    {
        [Header("Kimlik")]
        public string DisplayName = "Saldırı";
        [Tooltip("Animator'da tetiklenecek durum adı (animasyonlar gelince).")]
        public string AnimState = "";

        [Header("Zamanlama (sn)")]
        [Min(0)] public float Startup = 0.12f;
        [Min(0.01f)] public float Active = 0.10f;
        [Min(0)] public float Recovery = 0.25f;
        [Tooltip("Saldırı başından bu kadar sn sonra kaçışla iptal edilebilir.")]
        [Min(0)] public float DodgeCancelAfter = 0.20f;

        [Header("Etki")]
        [Min(0)] public float Damage = 10f;
        [Tooltip("Düşmanın sarsılma direncine verilen hasar (sendeleme).")]
        [Min(0)] public float PoiseDamage = 10f;
        [Min(0)] public float Knockback = 2f;
        public bool Launch;
        [Tooltip("İsabette oyunun donma süresi (vuruş hissi).")]
        [Range(0f, 0.2f)] public float Hitstop = 0.05f;
        [Tooltip("Ölümcül vuruşta uzuv koparma olasılığı.")]
        [Range(0f, 1f)] public float GoreChance = 0.3f;

        [Header("Vuruş alanı (oyuncuya göre)")]
        public Vector3 HitboxOffset = new Vector3(0f, 1f, 1.2f);
        [Min(0.05f)] public float HitboxRadius = 1.2f;
        [Tooltip("Saldırı sırasında ileri atılma mesafesi (m).")]
        [Min(0)] public float Lunge = 0.4f;

        [Header("Kombo")]
        public AttackData NextLight;
        public AttackData NextHeavy;

        public float Duration => Startup + Active + Recovery;
        public float ActiveStart => Startup;
        public float ActiveEnd => Startup + Active;

        public AttackData Next(AttackInput input) => input == AttackInput.Heavy ? NextHeavy : NextLight;
    }

    public enum AttackInput { None, Light, Heavy }
}

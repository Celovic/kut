using UnityEngine;

namespace Kut.Combat
{
    /// <summary>Silah: kombo kökleri ve 5 güçlendirme seviyesi (03_OYNANIS §4.6). L5 "Uyanış" Gök Demir ister.</summary>
    [CreateAssetMenu(menuName = "KUT/Silah", fileName = "Silah")]
    public sealed class WeaponData : ScriptableObject
    {
        public string DisplayName = "Ay Kılıçları";
        public AttackData LightRoot;
        public AttackData HeavyRoot;

        [Tooltip("Seviye 1..5 hasar çarpanı.")]
        public float[] DamageByLevel = { 1f, 1.15f, 1.3f, 1.5f, 1.75f };
        [Tooltip("Seviye 2..5'e geçiş için gereken Kut.")]
        public int[] KutCost = { 500, 1500, 3500, 0 };
        [Tooltip("Seviye 5 (Uyanış) için gereken Gök Demir.")]
        public int AwakeningSkyIron = 1;

        public AttackData Root(AttackInput input) => input == AttackInput.Heavy ? HeavyRoot : LightRoot;

        public float DamageMultiplier(int level) =>
            DamageByLevel[Mathf.Clamp(level, 1, DamageByLevel.Length) - 1];
    }
}

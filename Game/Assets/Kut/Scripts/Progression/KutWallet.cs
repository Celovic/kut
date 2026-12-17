using System;

namespace Kut.Progression
{
    /// <summary>
    /// Oyuncunun Kut'u (para + güçlendirme kaynağı, 03_OYNANIS §4.7) ve Gök Demir'i.
    /// Kayıt sistemi gelince buradan okunup yazılacak.
    /// </summary>
    public static class KutWallet
    {
        public static int Kut { get; private set; }
        public static int SkyIron { get; private set; }

        public static event Action<int> KutChanged;

        public static void Add(int amount)
        {
            if (amount <= 0) return;
            Kut += amount;
            KutChanged?.Invoke(Kut);
        }

        public static bool TrySpend(int amount)
        {
            if (amount < 0 || Kut < amount) return false;
            Kut -= amount;
            KutChanged?.Invoke(Kut);
            return true;
        }

        public static void AddSkyIron(int n) { if (n > 0) SkyIron += n; }

        public static bool TrySpendSkyIron(int n)
        {
            if (n < 0 || SkyIron < n) return false;
            SkyIron -= n; return true;
        }

        /// <summary>Kayıttan yükleme / testler.</summary>
        public static void Set(int kut, int skyIron)
        {
            Kut = Math.Max(0, kut); SkyIron = Math.Max(0, skyIron);
            KutChanged?.Invoke(Kut);
        }
    }

    /// <summary>Silah güçlendirme kuralı (Ocak noktalarında kullanılır).</summary>
    public static class WeaponUpgrade
    {
        /// <returns>Yükseltme yapıldıysa yeni seviye, yapılamadıysa mevcut seviye.</returns>
        public static int TryUpgrade(Combat.WeaponData w, int level)
        {
            if (level >= 5) return level;
            if (level == 4)                       // Uyanış: Gök Demir
                return KutWallet.TrySpendSkyIron(w.AwakeningSkyIron) ? 5 : level;
            int cost = w.KutCost[level - 1];
            return KutWallet.TrySpend(cost) ? level + 1 : level;
        }
    }
}

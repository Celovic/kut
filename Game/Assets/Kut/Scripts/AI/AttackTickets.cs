using System.Collections.Generic;

namespace Kut.AI
{
    /// <summary>
    /// Saldırı bileti (03_OYNANIS §4): aynı anda en fazla MaxTokens düşman saldırabilir, diğerleri çevreler.
    /// Ağır düşmanlar daha çok bilet harcar. Bilet bırakılınca kısa bir bekleme sonra yeniden verilir.
    /// Unity'den bağımsız, test edilebilir.
    /// </summary>
    public sealed class AttackTickets
    {
        public int MaxTokens;
        public float ReissueDelay;      // bilet bırakıldıktan sonra yeniden verilmeden önce bekleme

        readonly Dictionary<object, int> _holders = new();
        readonly Dictionary<object, float> _lastAttackEnd = new();
        float _blockedUntil;
        int _used;

        public AttackTickets(int maxTokens = 2, float reissueDelay = 0.35f)
        {
            MaxTokens = maxTokens; ReissueDelay = reissueDelay;
        }

        public int Used => _used;
        public bool Holds(object who) => _holders.ContainsKey(who);

        /// <summary>Bilet iste. cost: bu saldırının bilet maliyeti; personalCooldown: aynı düşmanın iki saldırısı arası.</summary>
        public bool TryAcquire(object who, int cost, float now, float personalCooldown = 1.2f)
        {
            if (_holders.ContainsKey(who)) return true;
            if (now < _blockedUntil) return false;
            if (_lastAttackEnd.TryGetValue(who, out var last) && now - last < personalCooldown) return false;
            if (_used + cost > MaxTokens) return false;
            _holders[who] = cost; _used += cost;
            return true;
        }

        public void Release(object who, float now)
        {
            if (!_holders.TryGetValue(who, out var cost)) return;
            _holders.Remove(who); _used -= cost;
            _lastAttackEnd[who] = now;
            _blockedUntil = now + ReissueDelay;
        }

        /// <summary>Ölen/yok olan düşmanı tamamen unut.</summary>
        public void Forget(object who)
        {
            if (_holders.TryGetValue(who, out var cost)) { _holders.Remove(who); _used -= cost; }
            _lastAttackEnd.Remove(who);
        }
    }
}

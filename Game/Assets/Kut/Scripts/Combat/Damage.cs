using UnityEngine;

namespace Kut.Combat
{
    public enum Team { Player, Enemy, Neutral }

    /// <summary>Bir vuruşun taşıdığı bilgi.</summary>
    public struct DamageInfo
    {
        public float Amount;
        public float Poise;
        public Vector3 Point;
        public Vector3 Direction;     // vuranın vurduğuna doğru, yatay
        public float Knockback;
        public bool Launch;
        public float GoreChance;
        public GameObject Source;
        public Team SourceTeam;
    }

    /// <summary>Hasar alabilen her şey (düşman, oyuncu, kırılabilir obje).</summary>
    public interface IDamageable
    {
        Team Team { get; }
        bool IsDead { get; }
        /// <returns>Vuruş işlendi mi (ölü/dokunulmaz ise false).</returns>
        bool TakeDamage(in DamageInfo info);
    }
}

namespace Kut.Combat
{
    public enum GuardResult { None, Blocked, Parried }

    /// <summary>Vuruşu karşılayan savunma (oyuncunun bloğu / savuşturması).</summary>
    public interface IGuard
    {
        GuardResult Check(in DamageInfo info);
    }

    /// <summary>Savuşturulunca sendeletilebilen saldırgan.</summary>
    public interface IStaggerable
    {
        void ForceStagger(float duration);
    }
}

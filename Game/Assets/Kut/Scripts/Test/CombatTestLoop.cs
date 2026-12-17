using System.Collections.Generic;
using Kut.AI;
using Kut.Combat;
using Kut.Gore;
using Kut.Player;
using UnityEngine;

namespace Kut.Test
{
    /// <summary>
    /// Dövüş deneme sahnesinin döngüsü: ölen düşman yere yığılır, birkaç sn sonra arenanın kenarında yeniden doğar;
    /// oyuncu ölürse ortada yeniden başlar. Sadece deneme içindir.
    /// </summary>
    public sealed class CombatTestLoop : MonoBehaviour
    {
        public PlayerController Player;
        public float RespawnDelay = 4f;
        public float ArenaRadius = 12f;

        readonly List<(EnemyBrain e, float at)> _dead = new();
        float _playerDeadAt = -1f;

        void OnEnable() => EnemyDirector.EnemyKilled += OnKilled;
        void OnDisable() => EnemyDirector.EnemyKilled -= OnKilled;

        void OnKilled(EnemyBrain e, DamageInfo _) => _dead.Add((e, Time.time + RespawnDelay));

        void Update()
        {
            for (int i = _dead.Count - 1; i >= 0; i--)
            {
                var (e, at) = _dead[i];
                if (e == null) { _dead.RemoveAt(i); continue; }
                if (Time.time < at)
                {
                    e.transform.rotation = Quaternion.Slerp(e.transform.rotation,
                        Quaternion.Euler(85f, e.transform.eulerAngles.y, 0f), Time.deltaTime * 6f);
                    continue;
                }
                Respawn(e);
                _dead.RemoveAt(i);
            }

            if (Player != null && Player.Current == PlayerController.State.Dead)
            {
                if (_playerDeadAt < 0f) _playerDeadAt = Time.time + 3f;
                else if (Time.time >= _playerDeadAt)
                {
                    _playerDeadAt = -1f;
                    var cc = Player.GetComponent<CharacterController>();
                    cc.enabled = false; Player.transform.position = Vector3.zero; cc.enabled = true;
                    Player.Revive();
                }
            }
        }

        void Respawn(EnemyBrain e)
        {
            float a = Random.Range(0f, Mathf.PI * 2f);
            var pos = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * ArenaRadius;
            e.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(-pos));
            e.GetComponent<DismemberTarget>()?.RestoreAll();
            e.Revive();
        }
    }
}

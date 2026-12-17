using System.Collections.Generic;
using Kut.AI;
using Kut.Combat;
using UnityEngine;

namespace Kut.Progression
{
    /// <summary>
    /// Ölen düşmandan saçılan altın Kut küreleri: kısa süre saçılır, sonra oyuncuya uçar ve toplanır (GoW kırmızı küre hissi).
    /// Havuzlu; kare başına bellek ayırmaz.
    /// </summary>
    public sealed class KutOrbs : MonoBehaviour
    {
        public Material OrbMaterial;
        public int MaxOrbs = 40;
        public int KutPerOrb = 5;
        public float ScatterTime = 0.45f;
        public float HomingSpeed = 14f;

        struct Orb { public Transform T; public Vector3 Vel; public float Age; public bool Live; }

        Orb[] _orbs;
        Transform _player;
        int _cursor;

        void Start()
        {
            _orbs = new Orb[MaxOrbs];
            for (int i = 0; i < MaxOrbs; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(go.GetComponent<Collider>());
                go.name = "KutKuresi";
                go.transform.SetParent(transform, false);
                go.transform.localScale = Vector3.one * 0.18f;
                var r = go.GetComponent<MeshRenderer>();
                r.sharedMaterial = OrbMaterial;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                go.SetActive(false);
                _orbs[i].T = go.transform;
            }
            var p = GameObject.FindWithTag("Player");
            if (p != null) _player = p.transform;
            EnemyDirector.EnemyKilled += OnKilled;
        }

        void OnDestroy() => EnemyDirector.EnemyKilled -= OnKilled;

        void OnKilled(EnemyBrain e, DamageInfo _)
        {
            int reward = e.Data != null ? e.Data.KutReward : 0;
            int count = Mathf.Clamp(Mathf.CeilToInt(reward / (float)KutPerOrb), 1, 12);
            Spawn(e.transform.position + Vector3.up, count);
        }

        public void Spawn(Vector3 at, int count)
        {
            for (int k = 0; k < count; k++)
            {
                ref var o = ref _orbs[_cursor];
                _cursor = (_cursor + 1) % _orbs.Length;
                if (o.Live) KutWallet.Add(KutPerOrb);          // havuz dolu: eskisini hemen topla, kaybolmasın
                o.T.position = at;
                var r = Random.insideUnitCircle;
                o.Vel = new Vector3(r.x, 0f, r.y) * 3f + Vector3.up * Random.Range(3f, 5f);
                o.Age = 0f; o.Live = true;
                o.T.gameObject.SetActive(true);
            }
        }

        void Update()
        {
            if (_orbs == null) return;
            float dt = Time.deltaTime;
            Vector3 target = _player != null ? _player.position + Vector3.up : Vector3.zero;
            for (int i = 0; i < _orbs.Length; i++)
            {
                ref var o = ref _orbs[i];
                if (!o.Live) continue;
                o.Age += dt;
                if (o.Age < ScatterTime || _player == null)
                {
                    o.Vel += Physics.gravity * dt;
                    o.T.position += o.Vel * dt;
                    if (o.T.position.y < 0.2f) { var p = o.T.position; p.y = 0.2f; o.T.position = p; o.Vel *= 0.5f; }
                    continue;
                }
                float speed = HomingSpeed * (1f + (o.Age - ScatterTime) * 2f);
                o.T.position = Vector3.MoveTowards(o.T.position, target, speed * dt);
                if ((o.T.position - target).sqrMagnitude < 0.25f)
                {
                    o.Live = false;
                    o.T.gameObject.SetActive(false);
                    KutWallet.Add(KutPerOrb);
                }
            }
        }
    }
}

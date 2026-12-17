using Kut.Combat;
using UnityEngine;

namespace Kut.AI
{
    /// <summary>
    /// Düşman mermileri (Körmös Okçu okları) için havuz. Fizik bileşeni yok: her kare küçük küre taraması.
    /// Oyuncunun bloğu/savuşturması Health.Guard üzerinden normal çalışır.
    /// </summary>
    public sealed class EnemyProjectiles : MonoBehaviour
    {
        public Material Material;
        public int Max = 16;
        public float Radius = 0.3f;
        public float Life = 3f;
        public LayerMask HitMask = ~0;

        public static EnemyProjectiles Instance { get; private set; }

        struct P { public Transform T; public Vector3 Vel; public float Age; public bool Live; public DamageInfo Info; }
        P[] _p;
        int _cursor;
        readonly Collider[] _buf = new Collider[8];

        void Awake() => Instance = this;
        void OnDestroy() { if (Instance == this) Instance = null; }

        void Start()
        {
            _p = new P[Max];
            for (int i = 0; i < Max; i++)
            {
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(go.GetComponent<Collider>());
                go.name = "Ok";
                go.transform.SetParent(transform, false);
                go.transform.localScale = new Vector3(0.05f, 0.05f, 0.8f);
                var r = go.GetComponent<MeshRenderer>();
                r.sharedMaterial = Material; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                go.SetActive(false);
                _p[i].T = go.transform;
            }
        }

        public void Fire(Vector3 from, Vector3 dir, float speed, in DamageInfo info)
        {
            if (_p == null) return;
            ref var p = ref _p[_cursor]; _cursor = (_cursor + 1) % _p.Length;
            p.T.SetPositionAndRotation(from, Quaternion.LookRotation(dir));
            p.Vel = dir.normalized * speed; p.Age = 0f; p.Live = true; p.Info = info;
            p.T.gameObject.SetActive(true);
        }

        void Update()
        {
            if (_p == null) return;
            float dt = Time.deltaTime;
            for (int i = 0; i < _p.Length; i++)
            {
                ref var p = ref _p[i];
                if (!p.Live) continue;
                p.Age += dt;
                p.T.position += p.Vel * dt;
                if (p.Age > Life || p.T.position.y < 0f) { Kill(ref p); continue; }
                int n = Physics.OverlapSphereNonAlloc(p.T.position, Radius, _buf, HitMask, QueryTriggerInteraction.Ignore);
                for (int k = 0; k < n; k++)
                {
                    var d = _buf[k].GetComponentInParent<IDamageable>();
                    if (d == null)
                    {
                        // Duvar/sütun: ok saplanıp kaybolur (zemin hariç: yükseklik kontrolü yukarıda)
                        if (!_buf[k].isTrigger && _buf[k].attachedRigidbody == null && _buf[k].GetComponentInParent<EnemyBrain>() == null) { Kill(ref p); break; }
                        continue;
                    }
                    if (d.Team == p.Info.SourceTeam) continue;
                    var info = p.Info; info.Point = p.T.position; info.Direction = new Vector3(p.Vel.x, 0f, p.Vel.z).normalized;
                    d.TakeDamage(info);
                    Kill(ref p); break;
                }
            }
        }

        static void Kill(ref P p) { p.Live = false; p.T.gameObject.SetActive(false); }
    }
}

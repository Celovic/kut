using System.Collections.Generic;
using Kut.Core;
using UnityEngine;

namespace Kut.Test
{
    /// <summary>
    /// Faz 0 yük testi: gri arena, kademeye göre düşman sayısı, sürekli kesme/koparma, kan ve kan izi.
    /// Telefonu gerçek savaş yükü altında ölçmek içindir (oynanış değildir).
    /// </summary>
    public sealed class StressArena : MonoBehaviour
    {
        [Header("Materyaller (editör atar)")]
        public Material Stone, Enemy, Flesh, Blood, BloodDecal, Fire, Hero;

        Tier _tier;
        TierProfile _p;
        readonly List<Dummy> _enemies = new();
        readonly Queue<Rigidbody> _partPool = new();
        readonly LinkedList<Rigidbody> _activeParts = new();
        Transform[] _decals;
        int _decalIdx;
        ParticleSystem _blood;
        float _killTimer;
        Transform _cam, _hero;
        Light[] _fires;
        float _camAngle;

        void Start()
        {
            _tier = DeviceTier.Detect();
            _p = TierProfile.For(_tier);
            BuildArena();
            int count = _tier == Tier.High ? 20 : _tier == Tier.Mid ? 12 : 8;
            for (int i = 0; i < count; i++) _enemies.Add(new Dummy(this, i, count));
            for (int i = 0; i < _p.MaxGoreParts; i++) _partPool.Enqueue(NewPart());
            _decals = new Transform[_p.MaxBloodDecals];
            for (int i = 0; i < _decals.Length; i++)
            {
                var d = GameObject.CreatePrimitive(PrimitiveType.Quad).transform;
                Kill(d.GetComponent<Collider>());
                d.GetComponent<Renderer>().sharedMaterial = BloodDecal;
                d.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                d.rotation = Quaternion.Euler(90, 0, 0);
                d.gameObject.SetActive(false);
                _decals[i] = d;
            }
            _blood = BuildBloodParticles();
        }

        // ---------- Arena ----------
        void BuildArena()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.12f, 0.08f, 0.07f);
            RenderSettings.fogStartDistance = 15; RenderSettings.fogEndDistance = 60;
            RenderSettings.ambientLight = new Color(0.18f, 0.14f, 0.16f);

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.transform.localScale = new Vector3(8, 1, 8);
            ground.GetComponent<Renderer>().sharedMaterial = Stone;

            for (int i = 0; i < 12; i++)        // sütunlar
            {
                float a = i * Mathf.PI * 2 / 12;
                var c = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                c.transform.position = new Vector3(Mathf.Cos(a) * 16, 4, Mathf.Sin(a) * 16);
                c.transform.localScale = new Vector3(1.6f, 4, 1.6f);
                c.GetComponent<Renderer>().sharedMaterial = Stone;
                c.isStatic = true;
            }

            var sun = new GameObject("Tutulma Isigi").AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.55f, 0.35f);
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(35, -40, 0);

            int fireCount = _tier == Tier.Low ? 2 : 4;   // ek ışık maliyeti kademeye göre
            _fires = new Light[fireCount];
            for (int i = 0; i < fireCount; i++)
            {
                float a = i * Mathf.PI * 2 / fireCount + 0.4f;
                var pos = new Vector3(Mathf.Cos(a) * 11, 1.2f, Mathf.Sin(a) * 11);
                var brazier = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                brazier.transform.position = pos - Vector3.up * 0.6f;
                brazier.transform.localScale = new Vector3(1, 0.6f, 1);
                brazier.GetComponent<Renderer>().sharedMaterial = Stone;
                var l = new GameObject("Ates").AddComponent<Light>();
                l.type = LightType.Point; l.range = 9; l.color = new Color(1f, 0.5f, 0.2f); l.intensity = 3;
                l.transform.position = pos + Vector3.up * 0.5f;
                _fires[i] = l;
                BuildEmbers(pos);
            }

            _hero = new GameObject("Bars (yer tutucu)").transform;
            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.transform.SetParent(_hero, false); body.transform.localPosition = Vector3.up;
            body.GetComponent<Renderer>().sharedMaterial = Hero;
            for (int s = -1; s <= 1; s += 2)        // iki hilal kılıç
            {
                var blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Kill(blade.GetComponent<Collider>());
                blade.transform.SetParent(_hero, false);
                blade.transform.localPosition = new Vector3(s * 1.6f, 1.2f, 0);
                blade.transform.localScale = new Vector3(1.2f, 0.06f, 0.25f);
                blade.GetComponent<Renderer>().sharedMaterial = Flesh;
            }

            var cam = Camera.main != null ? Camera.main : new GameObject("Kamera").AddComponent<Camera>();
            cam.farClipPlane = 80; cam.fieldOfView = 55;
            _cam = cam.transform;
        }

        void BuildEmbers(Vector3 pos)
        {
            var ps = new GameObject("Kivilcim").AddComponent<ParticleSystem>();
            ps.transform.position = pos;
            var main = ps.main;
            main.startLifetime = 1.6f; main.startSpeed = 1.5f; main.startSize = 0.08f;
            main.startColor = new Color(1f, 0.6f, 0.2f); main.maxParticles = _tier == Tier.Low ? 30 : 80;
            main.gravityModifier = -0.15f;
            var em = ps.emission; em.rateOverTime = _tier == Tier.Low ? 15 : 40;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 15; sh.radius = 0.4f;
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = Fire;
        }

        ParticleSystem BuildBloodParticles()
        {
            var ps = new GameObject("Kan").AddComponent<ParticleSystem>();
            var main = ps.main;
            main.playOnAwake = false; main.loop = false;
            main.startLifetime = 0.9f; main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.18f);
            main.gravityModifier = 1.5f; main.maxParticles = _tier == Tier.Low ? 120 : 300;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var em = ps.emission; em.rateOverTime = 0;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 35; sh.radius = 0.05f;
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = Blood;
            return ps;
        }

        // ---------- Gore ----------
        Rigidbody NewPart()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            go.name = "Parca";
            go.GetComponent<Renderer>().sharedMaterial = Flesh;
            var rb = go.AddComponent<Rigidbody>();
            rb.mass = 4; rb.interpolation = RigidbodyInterpolation.None;
            go.SetActive(false);
            return rb;
        }

        /// <summary>Kopan uzvu havuzdan alınan fizik parçasıyla değiştirir; sınır dolunca en eskisi geri dönüşür.</summary>
        public void SpawnGore(Transform limb, Vector3 dir)
        {
            Rigidbody rb = _partPool.Count > 0 ? _partPool.Dequeue() : RecycleOldest();
            var t = rb.transform;
            t.SetPositionAndRotation(limb.position, limb.rotation);
            t.localScale = limb.lossyScale;
            rb.gameObject.SetActive(true);
            rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
            rb.AddForce((dir + Vector3.up * 1.2f) * 6f, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 8f, ForceMode.Impulse);
            _activeParts.AddLast(rb);

            _blood.transform.SetPositionAndRotation(limb.position, Quaternion.LookRotation(dir + Vector3.up));
            _blood.Emit(_tier == Tier.Low ? 25 : 50);

            var d = _decals[_decalIdx]; _decalIdx = (_decalIdx + 1) % _decals.Length;
            d.position = new Vector3(limb.position.x + dir.x * 0.8f, 0.02f, limb.position.z + dir.z * 0.8f);
            d.localScale = Vector3.one * Random.Range(0.8f, 1.6f);
            d.rotation = Quaternion.Euler(90, Random.Range(0, 360f), 0);
            d.gameObject.SetActive(true);
        }

        Rigidbody RecycleOldest()
        {
            var rb = _activeParts.First.Value; _activeParts.RemoveFirst();
            rb.gameObject.SetActive(false);
            return rb;
        }

        static void Kill(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }

        // ---------- Döngü ----------
        /// <summary>Elle saat: klip kaydında oyun döngüsü olmadan kare kare ilerletmek için.</summary>
        public bool ManualClock;
        float _time;
        ParticleSystem[] _allPs;

        void Update() { if (!ManualClock) Step(Time.deltaTime); }

        public void ManualStart() => Start();

        public void Step(float dt)
        {
            _time += dt;
            float t = _time;
            _hero.Rotate(0, 540 * dt, 0);

            for (int i = 0; i < _enemies.Count; i++) _enemies[i].Tick(t, dt);

            _killTimer -= dt;
            if (_killTimer <= 0f)
            {
                _killTimer = 0.6f;
                var e = _enemies[Random.Range(0, _enemies.Count)];
                e.Hit(_hero.position, t);
            }

            if (ManualClock)
            {
                Physics.Simulate(dt);
                _allPs ??= FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None);
                foreach (var ps in _allPs) ps.Simulate(dt, true, false, false);
            }

            for (int i = 0; i < _fires.Length; i++)
                _fires[i].intensity = 2.6f + Mathf.PerlinNoise(t * 6f, i * 3.1f) * 1.2f;

            _camAngle += dt * 12f;
            float a = _camAngle * Mathf.Deg2Rad;
            _cam.position = new Vector3(Mathf.Cos(a) * 13f, 6.5f + Mathf.Sin(t * 0.3f), Mathf.Sin(a) * 13f);
            _cam.LookAt(new Vector3(0, 1.2f, 0));
        }

        /// <summary>Primitiflerden yapılmış insan yer tutucusu: kafa, gövde, 2 kol, 2 bacak.</summary>
        sealed class Dummy
        {
            readonly StressArena _a;
            readonly Transform _root;
            readonly Transform[] _limbs;   // 0 kafa, 1-2 kol, 3-4 bacak
            readonly float _phase, _radius;
            float _deadUntil = -1f;
            int _lost;

            public Dummy(StressArena a, int i, int count)
            {
                _a = a; _phase = i * 1.7f; _radius = 4f + (i % 3) * 2f;
                _root = new GameObject("Kormos_" + i).transform;
                Part(PrimitiveType.Cube, new Vector3(0, 1.25f, 0), new Vector3(0.6f, 0.8f, 0.35f), a.Enemy);   // gövde
                _limbs = new[]
                {
                    Part(PrimitiveType.Sphere,  new Vector3(0, 1.9f, 0),      Vector3.one * 0.38f,               a.Enemy),
                    Part(PrimitiveType.Capsule, new Vector3(-0.45f, 1.25f, 0), new Vector3(0.18f, 0.35f, 0.18f), a.Enemy),
                    Part(PrimitiveType.Capsule, new Vector3( 0.45f, 1.25f, 0), new Vector3(0.18f, 0.35f, 0.18f), a.Enemy),
                    Part(PrimitiveType.Capsule, new Vector3(-0.17f, 0.45f, 0), new Vector3(0.22f, 0.45f, 0.22f), a.Enemy),
                    Part(PrimitiveType.Capsule, new Vector3( 0.17f, 0.45f, 0), new Vector3(0.22f, 0.45f, 0.22f), a.Enemy),
                };
            }

            Transform Part(PrimitiveType type, Vector3 pos, Vector3 scale, Material m)
            {
                var go = GameObject.CreatePrimitive(type);
                Kill(go.GetComponent<Collider>());
                go.transform.SetParent(_root, false);
                go.transform.localPosition = pos; go.transform.localScale = scale;
                go.GetComponent<Renderer>().sharedMaterial = m;
                return go.transform;
            }

            public void Tick(float t, float dt)
            {
                if (_deadUntil > 0f)
                {
                    if (t < _deadUntil)
                    {
                        _root.rotation = Quaternion.Slerp(_root.rotation, Quaternion.Euler(85, _root.eulerAngles.y, 0), dt * 6f);
                        return;
                    }
                    Revive();
                }
                float a = t * 0.4f + _phase;
                var pos = new Vector3(Mathf.Cos(a) * _radius, 0, Mathf.Sin(a) * _radius);
                _root.position = pos;
                _root.rotation = Quaternion.LookRotation(-pos.normalized + new Vector3(0.01f, 0, 0));
                float swing = Mathf.Sin(t * 6f + _phase) * 25f;
                _limbs[1].localRotation = Quaternion.Euler(swing, 0, 0);
                _limbs[2].localRotation = Quaternion.Euler(-swing, 0, 0);
                _limbs[3].localRotation = Quaternion.Euler(-swing, 0, 0);
                _limbs[4].localRotation = Quaternion.Euler(swing, 0, 0);
            }

            public void Hit(Vector3 from, float now)
            {
                if (_deadUntil > 0f) return;
                int idx = Random.Range(0, _limbs.Length);
                if (!_limbs[idx].gameObject.activeSelf) idx = 0;
                if (!_limbs[idx].gameObject.activeSelf) { Die(now); return; }
                var dir = (_root.position - from); dir.y = 0; dir.Normalize();
                _a.SpawnGore(_limbs[idx], dir);
                _limbs[idx].gameObject.SetActive(false);
                if (idx == 0 || ++_lost >= 2) Die(now);
            }

            void Die(float now) => _deadUntil = now + 2.5f;

            void Revive()
            {
                _deadUntil = -1f; _lost = 0;
                foreach (var l in _limbs) l.gameObject.SetActive(true);
                _root.rotation = Quaternion.identity;
            }
        }
    }
}

using System.Collections.Generic;
using Kut.AI;
using Kut.Combat;
using Kut.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace Kut.Gore
{
    /// <summary>
    /// 18+ vahşet sistemi (03_OYNANIS §4.11, 04_TEKNIK §6A): ölümcül vuruşta kafa/uzuv koparır.
    /// Kopan parça havuzdan alınan fizik nesnesidir; kan fışkırması + yer izi. Sınırlar kademeye göre,
    /// sınır dolunca en eskisi geri dönüştürülür (takılma olmaz). "Vahşet: Azaltılmış" ayarında koparma kapalı.
    /// </summary>
    public sealed class GoreSystem : MonoBehaviour
    {
        public Material BloodParticle, BloodDecal;
        [Tooltip("Ayarlar: false = Azaltılmış (koparma yok, az kan).")]
        public bool FullGore = true;

        public int ActiveParts => _active.Count;
        public int BleedCount { get; private set; }

        readonly Queue<Rigidbody> _pool = new();
        readonly LinkedList<Rigidbody> _active = new();
        Transform[] _decals;
        int _decalIdx;
        ParticleSystem _blood;
        TierProfile _p;

        void Start()
        {
            _p = TierProfile.For(DeviceTier.Detect());
            for (int i = 0; i < _p.MaxGoreParts; i++) _pool.Enqueue(NewPart());
            _decals = new Transform[_p.MaxBloodDecals];
            for (int i = 0; i < _decals.Length; i++) _decals[i] = NewDecal();
            _blood = NewBlood();
            EnemyDirector.EnemyKilled += OnKilled;
        }

        void OnDestroy() => EnemyDirector.EnemyKilled -= OnKilled;

        void OnKilled(EnemyBrain e, DamageInfo info)
        {
            BleedCount++;
            Vector3 at = e.transform.position + Vector3.up * 1.2f;
            Bleed(at, info.Direction, FullGore ? 1f : 0.4f);
            if (!FullGore) return;
            var t = e.GetComponent<DismemberTarget>();
            if (t == null || Random.value > info.GoreChance) return;

            // Kafa daha olası (GoW tarzı kesme bitirişleri), sonra kollar.
            float r = Random.value;
            LimbKind k = r < 0.45f ? LimbKind.Head : r < 0.65f ? LimbKind.ArmR : r < 0.85f ? LimbKind.ArmL : (Random.value < 0.5f ? LimbKind.LegL : LimbKind.LegR);
            if (!t.TryGet(k, out var part) && !t.TryGet(LimbKind.Head, out part)) return;
            Sever(part, info.Direction);
        }

        public void Sever(Transform part, Vector3 dir)
        {
            Rigidbody rb = _pool.Count > 0 ? _pool.Dequeue() : Recycle();
            var mf = part.GetComponent<MeshFilter>(); var mr = part.GetComponent<MeshRenderer>();
            if (mf != null) rb.GetComponent<MeshFilter>().sharedMesh = mf.sharedMesh;
            if (mr != null) rb.GetComponent<MeshRenderer>().sharedMaterial = mr.sharedMaterial;
            rb.transform.SetPositionAndRotation(part.position, part.rotation);
            rb.transform.localScale = part.lossyScale;
            rb.gameObject.SetActive(true);
            rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
            rb.AddForce((dir + Vector3.up * 1.3f) * 5f, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 6f, ForceMode.Impulse);
            _active.AddLast(rb);
            part.gameObject.SetActive(false);
            Bleed(part.position, dir, 1.2f);
        }

        public void Bleed(Vector3 at, Vector3 dir, float amount)
        {
            int n = Mathf.RoundToInt((_p.MaxGoreParts >= 16 ? 50 : _p.MaxGoreParts >= 8 ? 35 : 22) * amount);
            _blood.transform.SetPositionAndRotation(at, Quaternion.LookRotation(dir + Vector3.up * 0.6f));
            _blood.Emit(n);

            if (!Physics.Raycast(at + Vector3.up * 0.2f, Vector3.down, out var hit, 4f, ~0, QueryTriggerInteraction.Ignore)) return;
            var d = _decals[_decalIdx]; _decalIdx = (_decalIdx + 1) % _decals.Length;
            d.position = hit.point + hit.normal * 0.02f + new Vector3(dir.x, 0, dir.z) * 0.6f;
            d.rotation = Quaternion.LookRotation(-hit.normal) * Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            d.localScale = Vector3.one * Random.Range(0.8f, 1.6f) * amount;
            d.gameObject.SetActive(true);
        }

        Rigidbody Recycle()
        {
            var rb = _active.First.Value; _active.RemoveFirst();
            rb.gameObject.SetActive(false);
            return rb;
        }

        Rigidbody NewPart()
        {
            var go = new GameObject("KopanParca", typeof(MeshFilter), typeof(MeshRenderer), typeof(BoxCollider));
            go.transform.SetParent(transform, false);
            var rb = go.AddComponent<Rigidbody>(); rb.mass = 4f;
            go.SetActive(false);
            return rb;
        }

        Transform NewDecal()
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(go.GetComponent<Collider>());
            go.name = "KanIzi";
            go.transform.SetParent(transform, false);
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = BloodDecal; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false;
            go.SetActive(false);
            return go.transform;
        }

        ParticleSystem NewBlood()
        {
            var ps = new GameObject("Kan").AddComponent<ParticleSystem>();
            ps.transform.SetParent(transform, false);
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false; main.loop = false;
            main.startLifetime = 0.9f; main.startSpeed = new ParticleSystem.MinMaxCurve(2f, 6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.16f);
            main.gravityModifier = 1.6f; main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = _p.MaxGoreParts >= 16 ? 300 : 150;
            var em = ps.emission; em.rateOverTime = 0;
            var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 35; sh.radius = 0.05f;
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = BloodParticle;
            return ps;
        }
    }
}

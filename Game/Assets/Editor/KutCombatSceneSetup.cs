using System.IO;
using Kut.AI;
using Kut.CameraSystem;
using Kut.Combat;
using Kut.Gore;
using Kut.Player;
using Kut.Test;
using Kut.UI;
using Unity.AI.Navigation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace Kut.EditorTools
{
    /// <summary>
    /// Faz 1 dövüş deneme sahnesi: Bars (yer tutucu) + Ay Kılıçları kombo verisi + Körmösler + yönetmen kamerası
    /// + dokunmatik kontroller + kesme/koparma. Veri dosyalarını da üretir (Assets/Kut/Data).
    /// </summary>
    public static class KutCombatSceneSetup
    {
        const string DataDir = "Assets/Kut/Data";
        const string ScenePath = "Assets/Kut/Scenes/CombatTest.unity";

        [MenuItem("KUT/Faz 1/Dovus Deneme Sahnesini Olustur")]
        public static void Create()
        {
            Directory.CreateDirectory(DataDir + "/Saldirilar");
            var weapon = CreateWeapon();
            var kormos = CreateKormos();

            var lit = Shader.Find("Universal Render Pipeline/Lit");
            var unlit = Shader.Find("Universal Render Pipeline/Unlit");
            var particle = Shader.Find("Universal Render Pipeline/Particles/Unlit");
            var stone = KutSceneSetup.Mat("Tas", lit, new Color(0.35f, 0.33f, 0.31f), 0.15f);
            var enemyMat = KutSceneSetup.Mat("Kormos", lit, new Color(0.22f, 0.24f, 0.20f), 0.3f);
            var heroMat = KutSceneSetup.Mat("Bars", lit, new Color(0.55f, 0.42f, 0.30f), 0.35f);
            var bladeMat = KutSceneSetup.Mat("Kilic", lit, new Color(0.7f, 0.72f, 0.75f), 0.85f);
            var decal = KutSceneSetup.Mat("KanIzi", unlit, new Color(0.25f, 0.01f, 0.01f), 0f);
            var blood = KutSceneSetup.Mat("Kan", particle, new Color(0.55f, 0.02f, 0.02f), 0f);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Işık + ortam
            var sun = new GameObject("Gunes").AddComponent<Light>();
            sun.type = LightType.Directional; sun.shadows = LightShadows.Soft;
            sun.color = new Color(1f, 0.85f, 0.7f); sun.intensity = 1.2f;
            sun.transform.rotation = Quaternion.Euler(50, -30, 0);
            RenderSettings.ambientLight = new Color(0.3f, 0.28f, 0.3f);

            // Zemin + duvarlar (NavMesh için)
            var level = new GameObject("Seviye");
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Zemin"; ground.transform.SetParent(level.transform);
            ground.transform.localScale = new Vector3(4, 1, 4);
            ground.GetComponent<Renderer>().sharedMaterial = stone;
            for (int i = 0; i < 4; i++)
            {
                var w = GameObject.CreatePrimitive(PrimitiveType.Cube);
                w.name = "Duvar"; w.transform.SetParent(level.transform);
                float a = i * 90f;
                w.transform.rotation = Quaternion.Euler(0, a, 0);
                w.transform.position = w.transform.rotation * new Vector3(0, 1.5f, 20f);
                w.transform.localScale = new Vector3(40, 3, 1);
                w.GetComponent<Renderer>().sharedMaterial = stone;
            }
            for (int i = 0; i < 6; i++)
            {
                var p = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                p.name = "Sutun"; p.transform.SetParent(level.transform);
                float a = i * Mathf.PI / 3f + 0.5f;
                p.transform.position = new Vector3(Mathf.Cos(a) * 9f, 2.5f, Mathf.Sin(a) * 9f);
                p.transform.localScale = new Vector3(1.4f, 2.5f, 1.4f);
                p.GetComponent<Renderer>().sharedMaterial = stone;
            }
            foreach (Transform t in level.transform) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
            var surface = level.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.BuildNavMesh();
            AssetDatabase.DeleteAsset(DataDir + "/CombatTest_NavMesh.asset");
            AssetDatabase.CreateAsset(surface.navMeshData, DataDir + "/CombatTest_NavMesh.asset");

            // Oyuncu
            var player = new GameObject("Bars") { tag = "Player" };
            var cc = player.AddComponent<CharacterController>();
            cc.height = 1.9f; cc.radius = 0.4f; cc.center = new Vector3(0, 0.95f, 0);
            var ph = player.AddComponent<Health>(); ph.SetTeam(Team.Player); ph.Max = 200; ph.MaxPoise = 40;
            var pc = player.AddComponent<PlayerController>(); pc.Weapon = weapon;
            Visual(player.transform, PrimitiveType.Capsule, new Vector3(0, 0.95f, 0), new Vector3(0.8f, 0.95f, 0.8f), heroMat);
            Visual(player.transform, PrimitiveType.Cube, new Vector3(-0.55f, 1.1f, 0.5f), new Vector3(0.08f, 0.08f, 0.9f), bladeMat);
            Visual(player.transform, PrimitiveType.Cube, new Vector3( 0.55f, 1.1f, 0.5f), new Vector3(0.08f, 0.08f, 0.9f), bladeMat);

            // Sistemler
            var systems = new GameObject("Sistemler");
            var director = systems.AddComponent<EnemyDirector>(); director.Player = player.transform;
            var gore = systems.AddComponent<GoreSystem>(); gore.BloodParticle = blood; gore.BloodDecal = decal;
            var loop = systems.AddComponent<CombatTestLoop>(); loop.Player = pc;
            systems.AddComponent<TouchControls>();
            var orbs = systems.AddComponent<Kut.Progression.KutOrbs>();
            orbs.OrbMaterial = KutSceneSetup.Mat("KutKuresi", unlit, new Color(1f, 0.78f, 0.25f), 0f);
            var hud = new GameObject("Gosterge").AddComponent<CombatHud>(); hud.Player = ph; hud.Controller = pc;

            // Düşmanlar
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI * 2f / 6f;
                CreateEnemy(kormos, enemyMat, new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * 12f, i);
            }

            // Kamera
            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>(); cam.farClipPlane = 120f;
            camGo.AddComponent<AudioListener>();
            var dc = camGo.AddComponent<DirectorCamera>(); dc.Target = player.transform;
            camGo.transform.position = new Vector3(0, 9, -9);
            camGo.transform.LookAt(Vector3.up);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true),
                new EditorBuildSettingsScene("Assets/Kut/Scenes/StressTest.unity", true),
            };
            AssetDatabase.SaveAssets();
            Debug.Log("[KUT] Dovus deneme sahnesi olusturuldu: " + ScenePath);
        }

        static void CreateEnemy(EnemyData data, Material mat, Vector3 pos, int i)
        {
            var root = new GameObject("Kormos_" + i);
            root.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(-pos));
            var col = root.AddComponent<CapsuleCollider>(); col.height = 1.9f; col.radius = 0.4f; col.center = new Vector3(0, 0.95f, 0);
            var agent = root.AddComponent<NavMeshAgent>(); agent.radius = 0.45f; agent.height = 1.9f; agent.stoppingDistance = 0.2f;
            root.AddComponent<Health>().SetTeam(Team.Enemy);
            var brain = root.AddComponent<EnemyBrain>(); brain.Data = data;

            Visual(root.transform, PrimitiveType.Cube, new Vector3(0, 1.25f, 0), new Vector3(0.6f, 0.8f, 0.35f), mat);
            var dt = root.AddComponent<DismemberTarget>();
            dt.Limbs = new[]
            {
                new DismemberTarget.Limb { Kind = LimbKind.Head, Part = Visual(root.transform, PrimitiveType.Sphere,  new Vector3(0, 1.9f, 0), Vector3.one * 0.38f, mat) },
                new DismemberTarget.Limb { Kind = LimbKind.ArmL, Part = Visual(root.transform, PrimitiveType.Capsule, new Vector3(-0.45f, 1.25f, 0), new Vector3(0.18f, 0.35f, 0.18f), mat) },
                new DismemberTarget.Limb { Kind = LimbKind.ArmR, Part = Visual(root.transform, PrimitiveType.Capsule, new Vector3( 0.45f, 1.25f, 0), new Vector3(0.18f, 0.35f, 0.18f), mat) },
                new DismemberTarget.Limb { Kind = LimbKind.LegL, Part = Visual(root.transform, PrimitiveType.Capsule, new Vector3(-0.17f, 0.45f, 0), new Vector3(0.22f, 0.45f, 0.22f), mat) },
                new DismemberTarget.Limb { Kind = LimbKind.LegR, Part = Visual(root.transform, PrimitiveType.Capsule, new Vector3( 0.17f, 0.45f, 0), new Vector3(0.22f, 0.45f, 0.22f), mat) },
            };
        }

        static Transform Visual(Transform parent, PrimitiveType type, Vector3 pos, Vector3 scale, Material m)
        {
            var go = GameObject.CreatePrimitive(type);
            Object.DestroyImmediate(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = m;
            return go.transform;
        }

        // ---------- Veri ----------
        static WeaponData CreateWeapon()
        {
            // Ay Kılıçları: hızlı 3'lü hafif kombo (son vuruş geniş dönüş), ağır yer vuruşu, hafif→ağır fırlatma
            var l1 = Attack("AyKilic_Hafif1", "Çapraz Kesik", 0.08f, 0.08f, 0.18f, 8, 6, 1.5f, 0.04f, 0.25f, 1.1f, 0.5f);
            var l2 = Attack("AyKilic_Hafif2", "Ters Kesik",   0.08f, 0.08f, 0.20f, 9, 6, 1.5f, 0.04f, 0.3f, 1.1f, 0.5f);
            var l3 = Attack("AyKilic_Hafif3", "Zincir Dönüşü", 0.15f, 0.20f, 0.35f, 16, 18, 4f, 0.08f, 0.6f, 2.4f, 0.3f, offsetZ: 0f);
            var h1 = Attack("AyKilic_Agir1", "Yer Yaran",     0.30f, 0.12f, 0.45f, 24, 30, 5f, 0.10f, 0.7f, 1.8f, 0.6f);
            var lh = Attack("AyKilic_Firlat", "Gök Savuruşu", 0.20f, 0.12f, 0.40f, 14, 25, 3f, 0.08f, 0.4f, 1.4f, 0.4f, launch: true);
            l1.NextLight = l2; l2.NextLight = l3; l1.NextHeavy = lh; l2.NextHeavy = lh;
            foreach (var a in new[] { l1, l2, l3, h1, lh }) EditorUtility.SetDirty(a);

            var w = Load<WeaponData>(DataDir + "/AyKiliclari.asset");
            w.DisplayName = "Ay Kılıçları"; w.LightRoot = l1; w.HeavyRoot = h1;
            EditorUtility.SetDirty(w);
            return w;
        }

        static EnemyData CreateKormos()
        {
            var atk = Attack("Kormos_Darbe", "Körmös Darbesi", 0.25f, 0.12f, 0.5f, 12, 15, 2f, 0.05f, 0f, 1.1f, 0.3f);
            EditorUtility.SetDirty(atk);
            var d = Load<EnemyData>(DataDir + "/Kormos.asset");
            d.DisplayName = "Körmös"; d.Attacks = new[] { atk };
            d.MaxHealth = 45; d.MaxPoise = 15; d.MoveSpeed = 3.4f; d.AttackRange = 1.8f; d.Telegraph = 0.4f;
            var fin = Load<FinisherData>(DataDir + "/Bitirici_KafaKoparma.asset");
            fin.DisplayName = "Kafa Koparma";
            fin.Sequence = new[] { QteButton.Light, QteButton.Heavy, QteButton.Heavy };
            fin.TimePerPrompt = 1.1f; fin.HealthThreshold = 0.3f; fin.BonusKut = 20; fin.HealPlayer = 15f;
            EditorUtility.SetDirty(fin);
            d.Finisher = fin;
            EditorUtility.SetDirty(d);
            return d;
        }

        static AttackData Attack(string file, string name, float s, float act, float rec, float dmg, float poise,
                                 float kb, float hitstop, float gore, float radius, float lunge, bool launch = false, float offsetZ = 1.1f)
        {
            var a = Load<AttackData>($"{DataDir}/Saldirilar/{file}.asset");
            a.DisplayName = name; a.Startup = s; a.Active = act; a.Recovery = rec;
            a.DodgeCancelAfter = s + act * 0.5f;
            a.Damage = dmg; a.PoiseDamage = poise; a.Knockback = kb; a.Hitstop = hitstop; a.GoreChance = gore;
            a.HitboxRadius = radius; a.HitboxOffset = new Vector3(0, 1f, offsetZ); a.Lunge = lunge; a.Launch = launch;
            return a;
        }

        static T Load<T>(string path) where T : ScriptableObject
        {
            var a = AssetDatabase.LoadAssetAtPath<T>(path);
            if (a == null) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, path); }
            return a;
        }
    }
}

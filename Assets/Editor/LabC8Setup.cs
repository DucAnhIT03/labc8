using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class LabC8Setup
{
    private const string PrefabFolder = "Assets/Prefabs";

    [MenuItem("LABC8/Setup Full Prefab Lab")]
    public static void SetupFullLab()
    {
        EnsureFolder("Assets", "Prefabs");

        var enemyBase = CreateEnemyBasePrefab();
        var enemyFast = CreateEnemyVariant(enemyBase, "EnemyFast", new Color(0.2f, 1f, 0.2f), 4f);
        var enemyStrong = CreateEnemyVariant(enemyBase, "EnemyStrong", new Color(1f, 0.35f, 0.35f), 1.2f);

        var gunPrefab = CreateGunPrefab();
        var playerPrefab = CreatePlayerWithNestedGun(gunPrefab);

        var scene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity", OpenSceneMode.Single);
        BuildScene(scene, enemyBase, enemyFast, enemyStrong, playerPrefab);

        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveOpenScenes();

        Debug.Log("LAB C8 setup xong. Bấm Play để chạy, nhấn Space để spawn thêm enemy.");
    }

    [MenuItem("LABC8/Apply Lab3 Prefab Update")]
    public static void ApplyLab3Update()
    {
        var enemyPath = PrefabFolder + "/EnemyBase.prefab";
        var root = PrefabUtility.LoadPrefabContents(enemyPath);
        if (root == null)
        {
            Debug.LogError("Chưa có EnemyBase.prefab. Hãy chạy menu LABC8/Setup Full Prefab Lab trước.");
            return;
        }

        var sr = root.GetComponent<SpriteRenderer>();
        var box = root.GetComponent<BoxCollider2D>();

        if (sr != null)
        {
            sr.color = new Color(1f, 0.9f, 0.1f);
        }

        if (box != null)
        {
            box.size = new Vector2(1.35f, 1.35f);
        }

        PrefabUtility.SaveAsPrefabAsset(root, enemyPath);
        PrefabUtility.UnloadPrefabContents(root);

        AssetDatabase.SaveAssets();
        Debug.Log("Đã update EnemyBase (Lab 3). Mọi instance/variant trong Scene tự nhận thay đổi.");
    }

    private static GameObject CreateEnemyBasePrefab()
    {
        var go = new GameObject("EnemyBase");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        sr.color = new Color(0.7f, 0.85f, 1f);

        var collider = go.AddComponent<BoxCollider2D>();
        collider.size = new Vector2(1f, 1f);

        var agent = go.AddComponent<EnemyAgent>();
        agent.speed = 2f;
        agent.amplitude = 0.2f;

        var path = PrefabFolder + "/EnemyBase.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);

        AssetDatabase.DeleteAsset(PrefabFolder + "/Enemy.prefab");
        AssetDatabase.CopyAsset(path, PrefabFolder + "/Enemy.prefab");

        return prefab;
    }

    private static GameObject CreateEnemyVariant(GameObject basePrefab, string name, Color color, float speed)
    {
        var variantPath = PrefabFolder + "/" + name + ".prefab";
        var instance = (GameObject)PrefabUtility.InstantiatePrefab(basePrefab);
        instance.name = name;

        var sr = instance.GetComponent<SpriteRenderer>();
        var agent = instance.GetComponent<EnemyAgent>();
        if (sr != null) sr.color = color;
        if (agent != null) agent.speed = speed;

        var saved = PrefabUtility.SaveAsPrefabAsset(instance, variantPath);
        Object.DestroyImmediate(instance);

        return saved;
    }

    private static GameObject CreateGunPrefab()
    {
        var gun = new GameObject("Gun");
        var sr = gun.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 32, 12), new Vector2(0.5f, 0.5f), 32f);
        sr.color = new Color(0.2f, 0.2f, 0.2f);
        gun.transform.localScale = new Vector3(1.2f, 0.3f, 1f);

        var path = PrefabFolder + "/Gun.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(gun, path);
        Object.DestroyImmediate(gun);
        return prefab;
    }

    private static GameObject CreatePlayerWithNestedGun(GameObject gunPrefab)
    {
        var player = new GameObject("Player");
        var sr = player.AddComponent<SpriteRenderer>();
        sr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 32f);
        sr.color = new Color(0.3f, 0.7f, 1f);

        var gunInstance = (GameObject)PrefabUtility.InstantiatePrefab(gunPrefab);
        gunInstance.name = "Gun";
        gunInstance.transform.SetParent(player.transform);
        gunInstance.transform.localPosition = new Vector3(0.6f, 0.15f, 0f);

        var path = PrefabFolder + "/Player.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(player, path);

        Object.DestroyImmediate(player);

        return prefab;
    }

    private static void BuildScene(Scene scene, GameObject enemyBase, GameObject enemyFast, GameObject enemyStrong, GameObject playerPrefab)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            Object.DestroyImmediate(root);
        }

        var cam = new GameObject("Main Camera");
        var camera = cam.AddComponent<Camera>();
        cam.tag = "MainCamera";
        camera.orthographic = true;
        camera.orthographicSize = 5;
        cam.transform.position = new Vector3(0f, 0f, -10f);

        var global = new GameObject("LabC8_AutoSetup");
        global.AddComponent<LabInfoHUD>();

        var spawner = new GameObject("Spawner");
        spawner.transform.position = new Vector3(0f, -2.5f, 0f);
        var spawnerScript = spawner.AddComponent<EnemySpawner>();
        spawnerScript.enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabFolder + "/Enemy.prefab");
        spawnerScript.autoSpawn = true;
        spawnerScript.autoSpawnInterval = 2f;

        var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab, scene);
        player.transform.position = new Vector3(-4f, -1f, 0f);

        var e1 = (GameObject)PrefabUtility.InstantiatePrefab(enemyBase, scene);
        e1.name = "Enemy_Instance_A";
        e1.transform.position = new Vector3(-2f, 1f, 0f);
        e1.transform.localScale = new Vector3(1f, 1f, 1f);

        var e2 = (GameObject)PrefabUtility.InstantiatePrefab(enemyBase, scene);
        e2.name = "Enemy_Instance_B";
        e2.transform.position = new Vector3(0f, 1.2f, 0f);
        e2.transform.localScale = new Vector3(1.5f, 1.5f, 1f);

        var fast = (GameObject)PrefabUtility.InstantiatePrefab(enemyFast, scene);
        fast.name = "EnemyFast_Instance";
        fast.transform.position = new Vector3(2.2f, 1.1f, 0f);

        var strong = (GameObject)PrefabUtility.InstantiatePrefab(enemyStrong, scene);
        strong.name = "EnemyStrong_Instance";
        strong.transform.position = new Vector3(4f, 1f, 0f);
    }

    private static void EnsureFolder(string parent, string name)
    {
        var full = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(full))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}

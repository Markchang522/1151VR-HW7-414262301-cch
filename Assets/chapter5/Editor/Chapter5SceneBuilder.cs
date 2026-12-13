using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 一鍵建立 3D「接金幣」遊戲場景：選單 Chapter5 > Build Game Scene
public static class Chapter5SceneBuilder
{
    const string Dir = "Assets/chapter5";
    const string PrefabDir = Dir + "/Prefabs";
    const string MatDir = Dir + "/Materials";
    const string ScenePath = Dir + "/GameScene.unity";

    [MenuItem("Chapter5/Build Game Scene")]
    public static void Build()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        AssetDatabase.DeleteAsset(Dir + "/arrowPrefab.prefab");  // 舊版用不到了
        EnsureFolder(PrefabDir);
        EnsureFolder(MatDir);

        // 1. 材質（URP Lit）
        Material groundMat = MakeMat("Ground", new Color(0.45f, 0.70f, 0.40f), 0f, 0.2f);
        Material playerMat = MakeMat("Player", new Color(1.00f, 0.60f, 0.25f), 0f, 0.4f);
        Material eyeMat = MakeMat("Eye", new Color(0.05f, 0.05f, 0.05f), 0f, 0.8f);
        Material goldMat = MakeMat("Gold", new Color(1.00f, 0.78f, 0.15f), 0.6f, 0.75f);
        Material silverMat = MakeMat("Silver", new Color(0.85f, 0.87f, 0.92f), 0.6f, 0.75f);
        Material copperMat = MakeMat("Copper", new Color(0.80f, 0.45f, 0.22f), 0.6f, 0.65f);

        // 2. 新場景
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.55f, 0.57f, 0.62f);

        // 攝影機（透視）
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0, 4.5f, -13f);
        camGo.transform.rotation = Quaternion.Euler(8f, 0, 0);
        var cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = 50f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.62f, 0.80f, 0.95f);

        // 方向光
        var lightGo = new GameObject("Directional Light");
        lightGo.transform.rotation = Quaternion.Euler(50f, -30f, 0);
        var light = lightGo.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 1.2f;
        light.shadows = LightShadows.Soft;

        // 地板
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.localScale = new Vector3(2f, 1f, 1f);   // 20 x 10
        ground.GetComponent<Renderer>().sharedMaterial = groundMat;

        // 3. 角色（名稱必須是 player）：膠囊身體 + 兩顆眼睛
        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "player";
        player.transform.position = new Vector3(0, 1f, 0);
        player.GetComponent<Renderer>().sharedMaterial = playerMat;
        var rb = player.AddComponent<Rigidbody>();
        rb.isKinematic = true;   // 不受重力，只用來讓 Trigger 生效
        rb.useGravity = false;
        var pc = player.AddComponent<PlayerController>();
        foreach (float ex in new[] { -0.18f, 0.18f })
        {
            var eye = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            eye.name = "Eye";
            Object.DestroyImmediate(eye.GetComponent<Collider>());
            eye.transform.SetParent(player.transform, false);
            eye.transform.localPosition = new Vector3(ex, 0.45f, -0.42f);
            eye.transform.localScale = Vector3.one * 0.15f;
            eye.GetComponent<Renderer>().sharedMaterial = eyeMat;
        }

        // 4. 硬幣 Prefab（金幣最大、銅幣最小）
        GameObject gold = MakeCoinPrefab("coin_gold", goldMat, 1000, 1.2f);
        GameObject silver = MakeCoinPrefab("coin_silver", silverMat, 100, 1.0f);
        GameObject copper = MakeCoinPrefab("coin_copper", copperMat, 10, 0.85f);

        // 產生器
        var factory = new GameObject("ItemFactory").AddComponent<ItemFactory>();
        factory.goldPrefab = gold;
        factory.silverPrefab = silver;
        factory.copperPrefab = copper;

        // 導演（名稱必須是 GameDirector）
        var director = new GameObject("GameDirector").AddComponent<GameDirector>();

        // 5. UI
        var canvasGo = new GameObject("Canvas", typeof(RectTransform));
        canvasGo.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();
        Transform ui = canvasGo.transform;

        director.moneyText = CreateText("MoneyText", ui, "Money: 0", 48, TextAnchor.UpperLeft,
            new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -20), new Vector2(600, 80));
        director.timerText = CreateText("TimerText", ui, "Time: 60", 48, TextAnchor.UpperRight,
            new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -20), new Vector2(400, 80));

        // 硬幣面額說明
        var legend = CreateText("Legend", ui,
            "<color=#E6B422>● Gold 1000</color>    <color=#9AA0AA>● Silver 100</color>    <color=#C0703C>● Copper 10</color>",
            30, TextAnchor.LowerCenter, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 20), new Vector2(800, 50));
        legend.supportRichText = true;

        // 左右按鈕
        var lBtn = CreateImage("LButton", ui, LoadSprite("LButton"), new Vector2(0, 0),
            new Vector2(130, 130), new Vector2(200, 200)).gameObject.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(lBtn.onClick, pc.LButtonDown);
        var rBtn = CreateImage("RButton", ui, LoadSprite("RButton"), new Vector2(1, 0),
            new Vector2(-130, 130), new Vector2(200, 200)).gameObject.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(rBtn.onClick, pc.RButtonDown);

        // 結算面板（時間到才顯示）
        var panel = CreateImage("ResultPanel", ui, null, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
        var prt = (RectTransform)panel.transform;
        prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.sizeDelta = Vector2.zero;
        panel.color = new Color(0, 0, 0, 0.6f);
        director.resultPanel = panel.gameObject;
        director.resultText = CreateText("ResultText", panel.transform, "TIME UP!", 80, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 80), new Vector2(1000, 260));
        director.resultText.color = Color.white;

        var restartImg = CreateImage("RestartButton", panel.transform, null, new Vector2(0.5f, 0.5f),
            new Vector2(0, -130), new Vector2(320, 90));
        restartImg.color = new Color(1f, 0.8f, 0.2f);
        var restartBtn = restartImg.gameObject.AddComponent<Button>();
        UnityEventTools.AddPersistentListener(restartBtn.onClick, director.Restart);
        CreateText("Label", restartImg.transform, "RETRY", 44, TextAnchor.MiddleCenter,
            Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        var es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<InputSystemUIInputModule>();

        // 6. 存檔並加入 Build Settings
        EditorSceneManager.SaveScene(scene, ScenePath);
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        list.RemoveAll(s => s.path == ScenePath);
        list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
        EditorBuildSettings.scenes = list.ToArray();

        Debug.Log("Chapter5: 已建立 3D 場景 " + ScenePath + "，按 Play 開始遊戲。");
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int i = path.LastIndexOf('/');
        AssetDatabase.CreateFolder(path.Substring(0, i), path.Substring(i + 1));
    }

    static Material MakeMat(string name, Color color, float metallic, float smoothness)
    {
        string path = $"{MatDir}/{name}.mat";
        Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
        }
        mat.shader = shader;
        mat.color = color;   // 對應 _BaseColor / _Color
        if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("_Metallic")) mat.SetFloat("_Metallic", metallic);
        if (mat.HasProperty("_Smoothness")) mat.SetFloat("_Smoothness", smoothness);
        if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
        EditorUtility.SetDirty(mat);
        return mat;
    }

    // 硬幣 = 壓扁的圓柱，立起來面向鏡頭
    static GameObject MakeCoinPrefab(string name, Material mat, int value, float diameter)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.rotation = Quaternion.Euler(90f, 0, 0);
        go.transform.localScale = new Vector3(diameter, 0.05f, diameter);   // 厚度 0.1
        go.GetComponent<Renderer>().sharedMaterial = mat;

        go.GetComponent<Collider>().isTrigger = true;   // 只偵測接觸，不產生物理碰撞
        var rb = go.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        go.AddComponent<ItemController>().value = value;

        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabDir}/{name}.prefab");
        Object.DestroyImmediate(go);
        return prefab;
    }

    static Sprite LoadSprite(string name)
    {
        string path = $"{Dir}/{name}.png";
        var ti = (TextureImporter)AssetImporter.GetAtPath(path);
        if (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single)
        {
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Image CreateImage(string name, Transform parent, Sprite sprite, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = sprite != null;
        return img;
    }

    static Text CreateText(string name, Transform parent, string text, int fontSize, TextAnchor align,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(anchorMin.x == anchorMax.x ? anchorMin.x : 0.5f,
                               anchorMin.y == anchorMax.y ? anchorMin.y : 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        var t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text;
        t.fontSize = fontSize;
        t.fontStyle = FontStyle.Bold;
        t.alignment = align;
        t.color = new Color(0.15f, 0.15f, 0.15f);
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }
}

// 参考用ステージを自動で組み立てるエディター拡張です。
// Unity のメニュー「Tools > 参考ステージを作る」で実行すると、
// Assets/Scenes/StageSample.unity を新しく作ります（GameScene には触りません）。
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public static class StageSampleBuilder
{
    const string SpriteDir = "Assets/Sprites/StageSample";
    const string ScenePath = "Assets/Scenes/StageSample.unity";

    // 舞台の大きさ（カメラの Size 5・16:9 だと見える範囲は 約17.8 x 10）
    const float PlayWidth = 16f;   // 動ける範囲の横幅
    const float PlayHeight = 9f;   // 動ける範囲の縦幅
    const float WallThickness = 0.5f;

    [MenuItem("Tools/参考ステージを作る")]
    public static void Build()
    {
        // すでに作ってあるなら、開くだけにする
        if (File.Exists(ScenePath))
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Directory.CreateDirectory(SpriteDir);
        Sprite square = MakeSprite("Square", false);
        Sprite circle = MakeSprite("Circle", true);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // ---- カメラ ----
        var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        camGo.tag = "MainCamera";
        camGo.transform.position = new Vector3(0, 0, -10);
        var cam = camGo.GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 5f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(1f, 0.90f, 0.94f);

        // ---- ライト（URP 2D ではこれが無いとスプライトが真っ黒になる）----
        var lightGo = new GameObject("Global Light 2D");
        var light2d = lightGo.AddComponent<Light2D>();
        light2d.lightType = Light2D.LightType.Global;

        var stage = BuildStage(square, circle);

        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.Refresh();
        Selection.activeGameObject = stage.gameObject;
        Debug.Log("参考ステージを作りました: " + ScenePath);
    }

    // 舞台（背景・プレイエリア・飾り・壁）を今開いているシーンに作る
    public static Transform BuildStage(Sprite square, Sprite circle, bool withColliders = true)
    {
        var stage = new GameObject("Stage").transform;

        // 奥から順に: 背景(-10) → プレイエリア(-9) → 飾り(-8) → 壁(0)
        MakeBox("Background", stage, square, Vector2.zero, new Vector2(20f, 12f),
                new Color(1f, 0.84f, 0.90f), -10, false);
        MakeBox("PlayArea", stage, square, Vector2.zero, new Vector2(PlayWidth, PlayHeight),
                new Color(1f, 0.97f, 0.93f), -9, false);

        // 飾りの水玉（当たり判定なし）
        var deco = new GameObject("Decorations").transform;
        deco.SetParent(stage);
        var rand = new System.Random(7); // 毎回同じ並びになるように種を固定
        for (int i = 0; i < 14; i++)
        {
            float x = (float)(rand.NextDouble() - 0.5) * (PlayWidth - 1.5f);
            float y = (float)(rand.NextDouble() - 0.5) * (PlayHeight - 1.5f);
            float s = 0.4f + (float)rand.NextDouble() * 0.9f;
            MakeBox("Dot_" + i, deco, circle, new Vector2(x, y), new Vector2(s, s),
                    new Color(1f, 0.80f, 0.87f, 0.55f), -8, false);
        }

        // 外枠の壁（プレイエリアのすぐ外側に置く。withColliders が true なら BoxCollider2D 付き）
        var walls = new GameObject("Walls").transform;
        walls.SetParent(stage);
        Color wallColor = new Color(0.96f, 0.55f, 0.70f);
        float halfW = PlayWidth / 2f, halfH = PlayHeight / 2f, t = WallThickness;
        MakeBox("Wall_Top", walls, square, new Vector2(0, halfH + t / 2f),
                new Vector2(PlayWidth + t * 2f, t), wallColor, 0, withColliders);
        MakeBox("Wall_Bottom", walls, square, new Vector2(0, -halfH - t / 2f),
                new Vector2(PlayWidth + t * 2f, t), wallColor, 0, withColliders);
        MakeBox("Wall_Left", walls, square, new Vector2(-halfW - t / 2f, 0),
                new Vector2(t, PlayHeight), wallColor, 0, withColliders);
        MakeBox("Wall_Right", walls, square, new Vector2(halfW + t / 2f, 0),
                new Vector2(t, PlayHeight), wallColor, 0, withColliders);
        return stage;
    }

    // 自分の GameScene に舞台を入れて、Player が壁で止まるようにする
    [MenuItem("Tools/GameSceneに舞台を入れる")]
    public static void AddStageToGameScene()
    {
        const string gameScenePath = "Assets/Scenes/GameScene.unity";
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(gameScenePath);

        // 舞台（まだ無いときだけ作る）
        if (GameObject.Find("Stage") == null)
        {
            Directory.CreateDirectory(SpriteDir);
            BuildStage(MakeSprite("Square", false), MakeSprite("Circle", true));
        }

        // Player: 壁で止まるには Rigidbody2D と Collider2D の両方が必要
        var player = GameObject.Find("Player");
        if (player != null)
        {
            var rb = player.GetComponent<Rigidbody2D>();
            if (rb == null) rb = player.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;                 // 見下ろしなので重力なし
            rb.freezeRotation = true;             // ぶつかっても回らない
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // 速くても壁を抜けない
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;         // 動きをなめらかに

            if (player.GetComponent<Collider2D>() == null)
                player.AddComponent<CapsuleCollider2D>();

            var pc = player.GetComponent<PlayerController>();
            if (pc == null) pc = player.AddComponent<PlayerController>();
            pc.moveSpeed = 12f;
            EditorUtility.SetDirty(pc);
        }
        else Debug.LogWarning("Player が見つかりませんでした");

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log("GameScene に舞台を入れました");
    }

    // 四角(または丸)のスプライトを1つ置く
    static GameObject MakeBox(string name, Transform parent, Sprite sprite, Vector2 pos,
                              Vector2 size, Color color, int sortingOrder, bool withCollider)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent);
        go.transform.position = pos;
        go.transform.localScale = new Vector3(size.x, size.y, 1f); // スプライトは 1x1 なので、スケール＝大きさ
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = color;
        sr.sortingOrder = sortingOrder;
        if (withCollider) go.AddComponent<BoxCollider2D>();
        return go;
    }

    // 1x1 ユニットの白いスプライト画像を作って読み込む
    public static Sprite MakeSprite(string name, bool isCircle)
    {
        string path = SpriteDir + "/" + name + ".png";
        if (!File.Exists(path))
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
            for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float a = 1f;
                if (isCircle)
                {
                    float dx = x + 0.5f - n / 2f, dy = y + 0.5f - n / 2f;
                    a = Mathf.Clamp01(n / 2f - Mathf.Sqrt(dx * dx + dy * dy));
                }
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = n; // 64px = 1ユニット
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}

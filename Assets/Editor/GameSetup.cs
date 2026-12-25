// ライオン・にんじん・スコア表示を GameScene に入れるエディター拡張です。
// Unity のメニュー「Tools > ライオンとにんじんを入れる」で実行します（何回実行しても同じ結果になります）。
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class GameSetup
{
    const string GamePath = "Assets/Scenes/GameScene.unity";
    const string ResultPath = "Assets/Scenes/ResultScene.unity";
    const string CharDir = "Assets/Sprites/Characters/";
    static readonly Color TextBrown = new Color(0.47f, 0.28f, 0.34f);

    [MenuItem("Tools/ライオンとにんじんを入れる")]
    public static void Setup()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        AssetDatabase.Refresh();

        Sprite usagi = ImportSprite("Usagi.png");
        Sprite lion = ImportSprite("Lion.png");
        Sprite carrot = ImportSprite("Carrot.png");
        Sprite burrow = ImportSprite("Burrow.png");
        Sprite msgEscaped = ImportSprite("Msg_Escaped.png");
        Sprite msgEaten = ImportSprite("Msg_Eaten.png");
        if (usagi == null || lion == null || carrot == null || burrow == null || msgEscaped == null || msgEaten == null)
        {
            Debug.LogError("Assets/Sprites/Characters の画像が足りません");
            return;
        }

        var scene = EditorSceneManager.OpenScene(GamePath);

        GameObject playerGo = GameObject.Find("Player");
        GameObject canvasGo = GameObject.Find("Canvas");
        GameObject managerGo = GameObject.Find("GameManager");
        GameObject gaugeGo = GameObject.Find("TimerGauge");
        if (playerGo == null || canvasGo == null || managerGo == null || gaugeGo == null)
        {
            Debug.LogError("GameScene に Player / Canvas / GameManager / TimerGauge のどれかがありません");
            return;
        }

        // ---- プレイヤー（うさぎ）----
        playerGo.transform.position = Vector3.zero;
        SetLook(playerGo, usagi, 1.2f, 5);
        var playerCol = playerGo.GetComponent<CapsuleCollider2D>();
        if (playerCol != null)
        {
            // 当たり判定は体の部分だけ（耳には当たらない）
            Vector2 size = usagi.bounds.size;
            playerCol.direction = CapsuleDirection2D.Horizontal;
            playerCol.size = new Vector2(size.x * 0.85f, size.y * 0.5f);
            playerCol.offset = new Vector2(0f, -size.y * 0.2f);
            EditorUtility.SetDirty(playerCol);
        }
        var player = playerGo.GetComponent<PlayerController>();
        player.moveSpeed = 5f;
        player.boostStep = 2f;
        player.maxSpeed = 9f;
        player.boostDuration = 3f;
        EditorUtility.SetDirty(player);

        // ---- ライオン（2匹目は途中から出てくる）----
        MakeLion("Lion_1", lion, new Vector2(-6.5f, 3f));
        GameObject lion2 = MakeLion("Lion_2", lion, new Vector2(6.5f, -3f));

        // ---- にんじん ----
        MakeCarrot("Carrot_1", carrot, new Vector2(4.5f, 2f));
        MakeCarrot("Carrot_2", carrot, new Vector2(-4.5f, -2.2f));

        // ---- ゴール（うさぎの巣穴）: 右はしに置く。最初から入れる ----
        MakeGoal(burrow, new Vector2(7f, 0f));

        // ---- 画面のスコア表示（左上）----
        TMP_Text scoreText = MakeScoreText(canvasGo.transform);

        // ---- リング: スピードUPの残り時間の表示に使う ----
        var gauge = gaugeGo.GetComponent<Image>();
        gauge.fillAmount = 0f;
        EditorUtility.SetDirty(gauge);

        // ---- GameManager に、使うものを入れる ----
        var manager = managerGo.GetComponent<GameManager>();
        var so = new SerializedObject(manager);
        so.FindProperty("timerGauge").objectReferenceValue = gauge;
        so.FindProperty("scoreText").objectReferenceValue = scoreText;
        so.FindProperty("player").objectReferenceValue = player;
        so.FindProperty("secondLion").objectReferenceValue = lion2;
        so.FindProperty("resultSceneName").stringValue = "ResultScene";
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        SetupResult(usagi, lion, msgEscaped, msgEaten);

        EditorSceneManager.OpenScene(GamePath);
        Debug.Log("ライオンとにんじんを GameScene に入れました");
    }

    // リザルト: 「にげきった！」か「たべられちゃった…」を出せるようにする
    static void SetupResult(Sprite usagi, Sprite lion, Sprite msgEscaped, Sprite msgEaten)
    {
        var scene = EditorSceneManager.OpenScene(ResultPath);
        GameObject canvasGo = GameObject.Find("Canvas");
        GameObject managerGo = GameObject.Find("ResultManager");
        if (canvasGo == null || managerGo == null)
        {
            Debug.LogError("ResultScene に Canvas / ResultManager がありません");
            return;
        }
        Transform canvas = canvasGo.transform;

        // 「RESULT」の見出しのかわりに、結果の文字（画像）を出す
        Transform heading = canvas.Find("ResultHeading");
        if (heading != null) heading.gameObject.SetActive(false);

        Transform found = canvas.Find("ResultMessage");
        GameObject msgGo = found != null
            ? found.gameObject
            : new GameObject("ResultMessage", typeof(RectTransform), typeof(Image));
        msgGo.layer = canvasGo.layer;
        msgGo.transform.SetParent(canvas, false);
        var rt = msgGo.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(0, 168);
        rt.sizeDelta = new Vector2(760, 116);
        rt.localScale = Vector3.one;
        var msgImage = msgGo.GetComponent<Image>();
        msgImage.sprite = msgEaten;
        msgImage.preserveAspect = true;
        msgImage.raycastTarget = false;

        Transform characterT = canvas.Find("Mochi_Top");
        Image characterImage = characterT != null ? characterT.GetComponent<Image>() : null;

        var so = new SerializedObject(managerGo.GetComponent<ResultManager>());
        so.FindProperty("messageImage").objectReferenceValue = msgImage;
        so.FindProperty("characterImage").objectReferenceValue = characterImage;
        so.FindProperty("escapedMessage").objectReferenceValue = msgEscaped;
        so.FindProperty("eatenMessage").objectReferenceValue = msgEaten;
        so.FindProperty("escapedCharacter").objectReferenceValue = usagi;
        so.FindProperty("eatenCharacter").objectReferenceValue = lion;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    static void MakeGoal(Sprite sprite, Vector2 pos)
    {
        GameObject go = GameObject.Find("Goal");
        if (go == null) go = new GameObject("Goal");
        go.transform.position = pos;
        SetLook(go, sprite, 1.6f, 1); // キャラより奥に描く

        var col = GetOrAdd<CircleCollider2D>(go);
        col.isTrigger = true;         // すり抜ける当たり判定
        col.offset = Vector2.zero;
        col.radius = sprite.bounds.extents.x * 0.4f; // 穴のまん中あたりまで入ったらゴール

        GetOrAdd<Goal>(go);
    }

    // 見た目（画像・大きさ・重なり順）を決める。width はゲーム内での横幅
    static void SetLook(GameObject go, Sprite sprite, float width, int sortingOrder)
    {
        var sr = GetOrAdd<SpriteRenderer>(go);
        sr.sprite = sprite;
        sr.color = Color.white;
        sr.sortingOrder = sortingOrder;
        EditorUtility.SetDirty(sr);

        // 画像は 100px = 1ユニットで大きいので、横幅が width になるように縮める
        float scale = width / sprite.bounds.size.x;
        go.transform.localScale = new Vector3(scale, scale, 1f);
    }

    static GameObject MakeLion(string name, Sprite sprite, Vector2 pos)
    {
        GameObject go = GameObject.Find(name);
        if (go == null) go = new GameObject(name);
        go.transform.position = pos;
        SetLook(go, sprite, 1.6f, 4);

        var rb = GetOrAdd<Rigidbody2D>(go);
        rb.gravityScale = 0f;        // 重力なし
        rb.freezeRotation = true;    // ぶつかっても回らない
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = GetOrAdd<CircleCollider2D>(go);
        col.isTrigger = false;       // ぶつかる当たり判定（プレイヤーや壁、ほかのライオンと押し合う）
        col.offset = Vector2.zero;
        col.radius = sprite.bounds.extents.x * 0.78f; // たてがみの少し内側

        GetOrAdd<LionChaser>(go);
        return go;
    }

    static void MakeCarrot(string name, Sprite sprite, Vector2 pos)
    {
        GameObject go = GameObject.Find(name);
        if (go == null) go = new GameObject(name);
        go.transform.position = pos;
        SetLook(go, sprite, 0.7f, 3);

        var col = GetOrAdd<CircleCollider2D>(go);
        col.isTrigger = true;        // すり抜ける当たり判定（重なったことだけ分かる）
        col.offset = Vector2.zero;
        col.radius = sprite.bounds.extents.y * 0.8f;

        GetOrAdd<Carrot>(go);
    }

    static TMP_Text MakeScoreText(Transform canvas)
    {
        Transform found = canvas.Find("ScoreText");
        GameObject go = found != null
            ? found.gameObject
            : new GameObject("ScoreText", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.layer = canvas.gameObject.layer;
        go.transform.SetParent(canvas, false);

        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = new Vector2(-560, 405);
        rt.sizeDelta = new Vector2(560, 90);
        rt.localScale = Vector3.one;

        var tmp = go.GetComponent<TextMeshProUGUI>();
        if (tmp.font == null) tmp.font = TMP_Settings.defaultFontAsset;
        tmp.text = "Score: 0";
        tmp.fontSize = 56;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = TextBrown;
        tmp.alignment = TextAlignmentOptions.Left;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        EditorUtility.SetDirty(tmp);
        return tmp;
    }

    static T GetOrAdd<T>(GameObject go) where T : Component
    {
        T c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    static Sprite ImportSprite(string fileName)
    {
        string path = CharDir + fileName;
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return null;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}

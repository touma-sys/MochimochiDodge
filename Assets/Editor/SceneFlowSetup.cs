// タイトル → ゲーム → リザルト をつないで、見た目を「もちもち☆ドッジ」用に整えるエディター拡張です。
// Unity のメニュー「Tools > タイトルとリザルトをつなぐ」で実行します（何回実行しても同じ結果になります）。
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class SceneFlowSetup
{
    const string TitlePath = "Assets/Scenes/TitleScene.unity";
    const string GamePath = "Assets/Scenes/GameScene.unity";
    const string ResultPath = "Assets/Scenes/ResultScene.unity";
    const string UiDir = "Assets/Sprites/UI/";

    // ゲームの舞台と同じ色を使う
    static readonly Color CameraPink = new Color(1f, 0.90f, 0.94f);
    static readonly Color PalePink = new Color(1f, 0.84f, 0.90f);
    static readonly Color WallPink = new Color(0.96f, 0.55f, 0.70f);
    static readonly Color TextBrown = new Color(0.47f, 0.28f, 0.34f);

    static Sprite buttonSprite, panelSprite, logoSprite, mochiSprite, ringSprite;

    [MenuItem("Tools/タイトルとリザルトをつなぐ")]
    public static void Setup()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        AssetDatabase.Refresh();

        // 画像の読み込み設定（ボタンとパネルは「9スライス」: 角を伸ばさずに大きさを変えられる）
        buttonSprite = ImportSprite("Button.png", new Vector4(52, 60, 52, 52)); // 左, 下, 右, 上
        panelSprite = ImportSprite("Panel.png", new Vector4(48, 48, 48, 48));
        logoSprite = ImportSprite("TitleLogo.png", Vector4.zero);
        // タイトルとリザルトのキャラは、プレイヤーと同じうさぎ（無ければ、もち）
        mochiSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Usagi.png");
        if (mochiSprite == null) mochiSprite = ImportSprite("Mochi.png", Vector4.zero);
        ringSprite = ImportSprite("Ring.png", Vector4.zero);
        if (buttonSprite == null || panelSprite == null || logoSprite == null || mochiSprite == null || ringSprite == null)
        {
            Debug.LogError("Assets/Sprites/UI の画像が足りません");
            return;
        }

        SetupTitle();
        SetupResult();
        SetupGame();

        // ビルド設定: 一番上のシーンから始まる。LoadScene で呼ぶシーンは全部ここに入れる
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(TitlePath, true),
            new EditorBuildSettingsScene(GamePath, true),
            new EditorBuildSettingsScene(ResultPath, true),
        };

        EditorSceneManager.OpenScene(TitlePath);
        Debug.Log("タイトル → ゲーム → リザルト をつなぎました");
    }

    // ---------- タイトル ----------
    static void SetupTitle()
    {
        var scene = EditorSceneManager.OpenScene(TitlePath);
        Transform canvas = PrepareBackdropAndCanvas();

        var left = MakeImage(canvas, "Mochi_Left", mochiSprite, new Vector2(-610, -265), new Vector2(300, 310));
        left.rectTransform.localRotation = Quaternion.Euler(0, 0, 8);
        var right = MakeImage(canvas, "Mochi_Right", mochiSprite, new Vector2(640, -140), new Vector2(170, 200));
        right.rectTransform.localRotation = Quaternion.Euler(0, 0, -10);
        MakeImage(canvas, "TitleLogo", logoSprite, new Vector2(0, 170), new Vector2(1300, 240));

        StyleButton("StartButton", new Vector2(0, -200), new Vector2(420, 124), 54);
        GameObject startGo = GameObject.Find("StartButton");
        startGo.transform.SetAsLastSibling(); // ボタンを一番手前に

        // ゲーム終了ボタン: START ボタンを複製して作る（まだ無いときだけ）
        GameObject quitGo = GameObject.Find("QuitButton");
        if (quitGo == null)
        {
            quitGo = Object.Instantiate(startGo, canvas);
            quitGo.name = "QuitButton";
            quitGo.GetComponentInChildren<TMP_Text>().text = "exit";
        }
        StyleButton("QuitButton", new Vector2(0, -345), new Vector2(300, 100), 36);
        quitGo.transform.SetAsLastSibling();

        // TitleManager の quitButton に、今作ったボタンを入れる
        var titleManager = GameObject.Find("TitleManager").GetComponent<TitleManager>();
        var so = new SerializedObject(titleManager);
        so.FindProperty("quitButton").objectReferenceValue = quitGo.GetComponent<Button>();
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // ---------- リザルト ----------
    static void SetupResult()
    {
        var scene = EditorSceneManager.OpenScene(ResultPath);
        Transform canvas = PrepareBackdropAndCanvas();

        // 奥から順に: パネル → もち → 文字 → ボタン
        var panel = MakeImage(canvas, "ResultPanel", panelSprite, new Vector2(0, -20), new Vector2(980, 600), true);
        panel.transform.SetSiblingIndex(0);
        var mochi = MakeImage(canvas, "Mochi_Top", mochiSprite, new Vector2(0, 362), new Vector2(240, 190));
        mochi.transform.SetSiblingIndex(1);

        var score = GameObject.Find("ScoreText").GetComponent<TMP_Text>();
        Place(score.gameObject, new Vector2(0, 30), new Vector2(860, 170));
        score.fontSize = 110;
        score.fontStyle = FontStyles.Bold;
        score.color = TextBrown;
        score.alignment = TextAlignmentOptions.Center;
        score.textWrappingMode = TextWrappingModes.NoWrap;
        EditorUtility.SetDirty(score);

        var heading = MakeText(canvas, "ResultHeading", "RESULT", score.font, new Vector2(0, 178), new Vector2(700, 90));
        heading.fontSize = 58;
        heading.fontStyle = FontStyles.Bold;
        heading.characterSpacing = 22;
        heading.color = WallPink;

        StyleButton("RetryButton", new Vector2(-225, -205), new Vector2(400, 120), 38);
        StyleButton("TitleButton", new Vector2(225, -205), new Vector2(400, 120), 38);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // ---------- ゲーム ----------
    // 仮の終了条件: taitoru の GameManager（時間がなくなったらリザルトへ）をそのまま使う
    static void SetupGame()
    {
        var scene = EditorSceneManager.OpenScene(GamePath);

        var canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null)
        {
            canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.layer = LayerMask.NameToLayer("UI");
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        }
        SetupScaler(canvasGo);
        Transform canvas = canvasGo.transform;

        // 残り時間のリング（右上）。うすい輪の上に、減っていく輪を重ねる
        var pos = new Vector2(744, 366);
        var size = new Vector2(150, 150);
        var back = MakeImage(canvas, "TimerGauge_Back", ringSprite, pos, size);
        back.color = PalePink;
        var gauge = MakeImage(canvas, "TimerGauge", ringSprite, pos, size);
        gauge.color = WallPink;
        gauge.type = Image.Type.Filled;
        gauge.fillMethod = Image.FillMethod.Radial360;
        gauge.fillOrigin = (int)Image.Origin360.Top;
        gauge.fillClockwise = false;
        gauge.fillAmount = 1f;

        var gmGo = GameObject.Find("GameManager");
        if (gmGo == null)
        {
            gmGo = new GameObject("GameManager");
            var gm = gmGo.AddComponent<GameManager>();
            // [SerializeField] private な項目は SerializedObject 経由で設定する
            var so = new SerializedObject(gm);
            so.FindProperty("timerGauge").objectReferenceValue = gauge;
            so.FindProperty("resultSceneName").stringValue = "ResultScene";
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // プレイヤーの見た目は GameSetup（Tools > ライオンとにんじんを入れる）で決める

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
    }

    // プレイヤーの見た目を、タイトルにいる「もち」のキャラにする
    static void SetupPlayer()
    {
        var player = GameObject.Find("Player");
        if (player == null) { Debug.LogWarning("Player が見つかりませんでした"); return; }

        var sr = player.GetComponent<SpriteRenderer>();
        sr.sprite = mochiSprite;
        sr.color = Color.white;
        sr.sortingOrder = 5; // 壁や飾りより手前に出す
        EditorUtility.SetDirty(sr);

        // 画像は 100px = 1ユニットなので、そのままだと大きすぎる。横幅が PlayerWidth になるように縮める
        const float PlayerWidth = 1.3f;
        float scale = PlayerWidth / mochiSprite.bounds.size.x;
        player.transform.localScale = new Vector3(scale, scale, 1f);

        // 当たり判定も新しい形に合わせる（横長のカプセル。見た目より少し小さめ）
        var col = player.GetComponent<CapsuleCollider2D>();
        if (col != null)
        {
            col.direction = CapsuleDirection2D.Horizontal;
            col.offset = Vector2.zero;
            col.size = mochiSprite.bounds.size * 0.9f;
            EditorUtility.SetDirty(col);
        }
    }

    // ---------- 共通の部品 ----------

    // タイトルとリザルト共通: カメラの色・ゲームと同じ舞台の背景・Canvas の設定
    static Transform PrepareBackdropAndCanvas()
    {
        var cam = GameObject.Find("Main Camera").GetComponent<Camera>();
        cam.backgroundColor = CameraPink;
        EditorUtility.SetDirty(cam);

        if (GameObject.Find("Stage") == null)
        {
            // 当たり判定なしの舞台（見た目だけ）
            StageSampleBuilder.BuildStage(StageSampleBuilder.MakeSprite("Square", false),
                                          StageSampleBuilder.MakeSprite("Circle", true), false);
        }

        var canvasGo = GameObject.Find("Canvas");
        SetupScaler(canvasGo);
        return canvasGo.transform;
    }

    // 画面の大きさが変わっても同じ見た目になるように、1920x1080 を基準に拡大縮小する
    static void SetupScaler(GameObject canvasGo)
    {
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        EditorUtility.SetDirty(scaler);
    }

    // 画面の中心を基準に、位置と大きさを決める
    static void Place(GameObject go, Vector2 pos, Vector2 size)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        rt.localScale = Vector3.one;
    }

    // 画像を1枚置く（同じ名前のものがもうあれば、それを使い回す）
    static Image MakeImage(Transform parent, string name, Sprite sprite, Vector2 pos, Vector2 size, bool sliced = false)
    {
        Transform found = parent.Find(name);
        GameObject go = found != null ? found.gameObject : new GameObject(name, typeof(RectTransform), typeof(Image));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
        img.preserveAspect = !sliced;
        img.raycastTarget = false; // 飾りなのでクリックを受け取らない
        img.color = Color.white;
        Place(go, pos, size);
        return img;
    }

    // 文字を1つ置く（同じ名前のものがもうあれば、それを使い回す）
    static TMP_Text MakeText(Transform parent, string name, string text, TMP_FontAsset font, Vector2 pos, Vector2 size)
    {
        Transform found = parent.Find(name);
        GameObject go = found != null ? found.gameObject : new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.font = font;
        tmp.text = text;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;
        Place(go, pos, size);
        return tmp;
    }

    // 前に作ったボタンを、もちっとした見た目に変える（文字の中身はそのまま）
    static void StyleButton(string name, Vector2 pos, Vector2 size, float fontSize)
    {
        var go = GameObject.Find(name);
        Place(go, pos, size);

        var img = go.GetComponent<Image>();
        img.sprite = buttonSprite;
        img.type = Image.Type.Sliced;
        img.color = Color.white;
        EditorUtility.SetDirty(img);

        // マウスを乗せた時・押した時の色
        var button = go.GetComponent<Button>();
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.92f, 0.95f);
        colors.pressedColor = new Color(1f, 0.78f, 0.87f);
        colors.selectedColor = Color.white;
        button.colors = colors;
        EditorUtility.SetDirty(button);

        var label = go.GetComponentInChildren<TMP_Text>();
        label.text = label.text.Trim();
        label.fontSize = fontSize;
        label.fontStyle = FontStyles.Bold | FontStyles.UpperCase; // 大文字で表示（中身の文字は変えない）
        label.characterSpacing = 6;
        label.color = TextBrown;
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        // ボタンの下の「厚み」の分だけ、文字を少し上に寄せる
        RectTransform rt = label.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(0, 8);
        rt.offsetMax = Vector2.zero;
        EditorUtility.SetDirty(label);
    }

    // 画像をスプライトとして読み込む。border は9スライスのふちの幅（左, 下, 右, 上）
    static Sprite ImportSprite(string fileName, Vector4 border)
    {
        string path = UiDir + fileName;
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) return null;
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = 100;
        importer.spriteBorder = border;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}

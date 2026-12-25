// BGM・効果音を入れて、タイトルとリザルトのキャラをうさぎに変えるエディター拡張です。
// Unity のメニュー「Tools > 音とうさぎを入れる」で実行します（何回実行しても同じ結果になります）。
// GameScene は「BGM を足す」「にんじんに音を入れる」だけで、置いてある物の位置は変えません。
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class AudioSetup
{
    const string TitlePath = "Assets/Scenes/TitleScene.unity";
    const string GamePath = "Assets/Scenes/GameScene.unity";
    const string ResultPath = "Assets/Scenes/ResultScene.unity";
    const string AudioDir = "Assets/Audio/";

    [MenuItem("Tools/音とうさぎを入れる")]
    public static void Setup()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        AssetDatabase.Refresh();

        AudioClip bgmTitle = Load("BGM_Title.wav");
        AudioClip bgmGame = Load("BGM_Game.wav");
        AudioClip jingleEscaped = Load("Jingle_Escaped.wav");
        AudioClip jingleEaten = Load("Jingle_Eaten.wav");
        AudioClip seCarrot = Load("SE_Carrot.wav");
        Sprite usagi = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Characters/Usagi.png");
        if (bgmTitle == null || bgmGame == null || jingleEscaped == null || jingleEaten == null || seCarrot == null || usagi == null)
        {
            Debug.LogError("Assets/Audio の音、または Usagi.png が足りません");
            return;
        }

        // ---- タイトル ----
        var scene = EditorSceneManager.OpenScene(TitlePath);
        MakeAudio("BGM", bgmTitle, true, 0.5f);
        SetCharacter("Mochi_Left", usagi, new Vector2(-610, -265), new Vector2(300, 310));
        SetCharacter("Mochi_Right", usagi, new Vector2(640, -140), new Vector2(170, 200));
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---- リザルト ----
        scene = EditorSceneManager.OpenScene(ResultPath);
        SetCharacter("Mochi_Top", usagi, new Vector2(0, 362), new Vector2(240, 190));
        AudioSource jingle = MakeAudio("Jingle", null, false, 0.7f);
        GameObject managerGo = GameObject.Find("ResultManager");
        if (managerGo != null)
        {
            var so = new SerializedObject(managerGo.GetComponent<ResultManager>());
            so.FindProperty("jingleSource").objectReferenceValue = jingle;
            so.FindProperty("escapedJingle").objectReferenceValue = jingleEscaped;
            so.FindProperty("eatenJingle").objectReferenceValue = jingleEaten;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        // ---- ゲーム ----
        scene = EditorSceneManager.OpenScene(GamePath);
        MakeAudio("BGM", bgmGame, true, 0.45f);
        foreach (Carrot carrot in Object.FindObjectsByType<Carrot>(FindObjectsSortMode.None))
        {
            carrot.pickupSound = seCarrot;
            EditorUtility.SetDirty(carrot);
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);

        Debug.Log("音とうさぎを入れました");
    }

    static AudioClip Load(string fileName)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>(AudioDir + fileName);
    }

    // 音を鳴らす係（AudioSource）を作る。loop が true なら、シーンが始まると同時に流れ続ける
    static AudioSource MakeAudio(string name, AudioClip clip, bool loop, float volume)
    {
        GameObject go = GameObject.Find(name);
        if (go == null) go = new GameObject(name);
        AudioSource source = go.GetComponent<AudioSource>();
        if (source == null) source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = loop;
        source.playOnAwake = loop;
        source.volume = volume;
        EditorUtility.SetDirty(source);
        return source;
    }

    // Canvas の中のキャラの絵を差し替える
    static void SetCharacter(string name, Sprite sprite, Vector2 pos, Vector2 size)
    {
        GameObject go = GameObject.Find(name);
        if (go == null) return;
        var img = go.GetComponent<Image>();
        img.sprite = sprite;
        img.preserveAspect = true;
        EditorUtility.SetDirty(img);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }
}

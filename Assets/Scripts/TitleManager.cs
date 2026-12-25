using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;   // ゲーム終了ボタン

    void Start()
    {
        startButton.onClick.AddListener(OnStartButton);
        quitButton.onClick.AddListener(OnQuitButton);
    }

    void OnStartButton()
    {
        GameData.Score = 0;
        SceneManager.LoadScene("GameScene");
    }

    void OnQuitButton()
    {
#if UNITY_EDITOR
        // Unityエディターの中では、プレイを止める
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // ビルドしたゲーム（exe）では、ゲームを終了する
        Application.Quit();
#endif
    }
}

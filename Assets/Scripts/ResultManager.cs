using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class ResultManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button titleButton;

    [Header("結果の表示（逃げきった / 食べられた）")]
    [SerializeField] private Image messageImage;      // 「にげきった！」「たべられちゃった…」を出す場所
    [SerializeField] private Image characterImage;    // パネルの上のキャラ
    [SerializeField] private Sprite escapedMessage;
    [SerializeField] private Sprite eatenMessage;
    [SerializeField] private Sprite escapedCharacter; // うさぎ
    [SerializeField] private Sprite eatenCharacter;   

    [SerializeField] private Sprite HungerCharacter;
    [SerializeField] private Sprite HungerMessage;   // ← これを追加
    [Header("結果の音")]
    [SerializeField] private AudioSource jingleSource;
    [SerializeField] private AudioClip escapedJingle;
    [SerializeField] private AudioClip eatenJingle;
    [SerializeField] private AudioClip HungerJingle; //ウサギ空腹でにげきったらの音 

    void Start()
    {
        scoreText.text = "Score: " + GameData.Score;
        retryButton.onClick.AddListener(OnRetryButton);
        titleButton.onClick.AddListener(OnTitleButton);

        // ① 表示するものを入れる箱
        Sprite message;
        Sprite character;
        AudioClip jingle;

        // ② 結果は3種類。1回だけ判断して、箱に素材を入れる
        if (GameData.Escaped == false)
        {
            // 食べられた
            message = eatenMessage;
            character = eatenCharacter;
            jingle = eatenJingle;
        }
        else if (GameData.Starve == true)
        {
            // 逃げきったけど空腹
            message = HungerMessage;
            character = HungerCharacter;
            jingle = HungerJingle;
        }
        else
        {
            // 逃げきった（クリア）
            message = escapedMessage;
            character = escapedCharacter;
            jingle = escapedJingle;
        }

        // ③ 箱の中身を画面と音に渡す
        if (messageImage != null)
        {
            messageImage.sprite = message;
        }
        if (characterImage != null)
        {
            characterImage.sprite = character;
        }
        if (jingleSource != null)
        {
            jingleSource.clip = jingle;
            jingleSource.Play();
        }
    }

    void OnRetryButton()
    {
        SceneManager.LoadScene("GameScene");   // ゲーム本編のシーン名に変える
    }

    void OnTitleButton()
    {
        SceneManager.LoadScene("TitleScene");  // タイトルのシーン名に変える
    }
}

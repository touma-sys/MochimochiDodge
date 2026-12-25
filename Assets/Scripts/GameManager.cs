using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

// ゲーム中の進行係: スコア・2匹目のライオン・ゲームオーバー
public class GameManager : MonoBehaviour
{
    [SerializeField] Image timerGauge;                        // リングの画像（スピードUPの残り時間を表示）
    [SerializeField] TMP_Text scoreText;                      // 画面のスコア表示
    [SerializeField] PlayerController player;
    [SerializeField] GameObject secondLion;                   // 途中から出てくる2匹目のライオン
    [SerializeField] float secondLionTime = 20f;              // 2匹目が出てくるまでの秒数
    [SerializeField] int pointsPerSecond = 10;                // 1秒生き残るごとの点
    [SerializeField] int pointsPerCarrot = 100;               // にんじん1本の点
    [SerializeField] float eatenScoreRate = 0.5f;             // 食べられたときに残る点の割合（0.5 = 半分）
    [SerializeField] string resultSceneName = "ResultScene";  // リザルトのシーン名

    float playTime;     // 生き残っている時間
    int carrotCount;    // 取ったにんじんの数
    bool isFinished;

    void Awake()
    {
        // 2匹目は最初は隠しておく
        if (secondLion != null) secondLion.SetActive(false);
    }

    void Start()
    {
        GameData.Score = 0;
        GameData.Escaped = false;
        if (timerGauge != null) timerGauge.fillAmount = 0f;
    }

    void Update()
    { 
      
        if (isFinished) return;

        playTime += Time.deltaTime;
       
        // スコア = 生き残った時間の点 + にんじんの点
        GameData.Score = (int)(playTime * pointsPerSecond) + carrotCount * pointsPerCarrot;
        if (scoreText != null) scoreText.text = "Score: " + GameData.Score;
        
        // リング: スピードUPの残り時間（1 → 0）
        if (timerGauge != null && player != null) timerGauge.fillAmount = player.BoostRatio;

        // 時間がたったら2匹目のライオンを出す
        if (secondLion != null && !secondLion.activeSelf && playTime >= secondLionTime)
        {
            secondLion.SetActive(true);
        }
    }

    // にんじんを取ったときに Carrot から呼ばれる
    public void AddCarrot()
    {
        carrotCount++;
    }

    // ライオンに捕まったときに LionChaser から呼ばれる
    public void GameOver()
    {
        if (isFinished) return;
        isFinished = true;

        // 食べられたら点が減る（だから、欲ばりすぎる前に巣穴へ逃げたくなる）
        GameData.Escaped = false;
        GameData.Score = (int)(GameData.Score * eatenScoreRate);
        SceneManager.LoadScene(resultSceneName);
    }

    // 巣穴に入ったときに Goal から呼ばれる
    public void Escape()
    {
        if (isFinished) return;
        isFinished = true;
 if (carrotCount >= 5)
        {
            GameData.Starve = false;
        }
        else
        {
            GameData.Starve = true;
        }
        // 逃げきったら、ためた点がそのまま残る
        GameData.Escaped = true;
        SceneManager.LoadScene(resultSceneName);
       
    }
}

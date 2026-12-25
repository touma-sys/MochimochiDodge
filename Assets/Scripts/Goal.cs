using UnityEngine;

// うさぎの巣穴（ゴール）。うさぎが入ると「にげきった」でゲーム終了
// ライオンは巣穴に入れない（重なっても何も起きない）
public class Goal : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // プレイヤー以外（ライオンなど）は無視する
        if (other.GetComponent<PlayerController>() == null) return;

        GameManager gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null) gameManager.Escape();
    }
}

using UnityEngine;

// にんじん。プレイヤーがさわると、点が入ってスピードUP。そのあと別の場所に出直す
public class Carrot : MonoBehaviour
{
    [Header("出てくる範囲（中心からの 横・縦 の広さ）")]
    public Vector2 area = new Vector2(7f, 3.7f);

    [Header("プレイヤーからこの距離より近くには出ない")]
    public float minDistanceFromPlayer = 3f;

    [Header("取ったときの音")]
    public AudioClip pickupSound;

    // 「Is Trigger」にチェックを入れた当たり判定に、何かが重なった瞬間に呼ばれる
    void OnTriggerEnter2D(Collider2D other)
    {
        // プレイヤー以外（ライオンなど）は無視する
        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null) return;

        player.AddBoost();

        // 音を1回だけ鳴らす（カメラの位置で鳴らすと、いつも同じ大きさで聞こえる）
        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, Camera.main.transform.position, 0.8f);
        }

        GameManager gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null) gameManager.AddCarrot();

        MoveToRandomPlace(player.transform.position);
    }

    // 消して作り直すかわりに、同じにんじんを別の場所へ移動させる
    void MoveToRandomPlace(Vector2 playerPos)
    {
        Vector2 pos = transform.position;
        for (int i = 0; i < 20; i++)
        {
            pos = new Vector2(Random.Range(-area.x, area.x), Random.Range(-area.y, area.y));
            if (Vector2.Distance(pos, playerPos) >= minDistanceFromPlayer) break;
        }
        transform.position = pos;
    }
}

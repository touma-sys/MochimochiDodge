using UnityEngine;

// プレイヤーを追いかけるライオン。さわられたらゲームオーバー
[RequireComponent(typeof(Rigidbody2D))]
public class LionChaser : MonoBehaviour
{
    [Header("最初の速さ（プレイヤーのふだんの速さより少し速い）")]
    public float speed = 5.5f;

    [Header("1秒ごとに増える速さ")]
    public float speedUpPerSecond = 0.03f;

    [Header("速さの上限")]
    public float maxSpeed = 7.5f;

    [Header("動き出すまでの待ち時間（秒）")]
    public float startDelay = 1f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Transform target;   // 追いかける相手
    private float waitLeft;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        waitLeft = startDelay;

        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player != null) target = player.transform;
    }

    void FixedUpdate()
    {
        if (target == null) return;

        // 出てきてすぐは動かない（いきなり捕まるのを防ぐ）
        if (waitLeft > 0f)
        {
            waitLeft -= Time.fixedDeltaTime;
            return;
        }

        // 少しずつ速くなる（上限あり）
        speed = Mathf.Min(speed + speedUpPerSecond * Time.fixedDeltaTime, maxSpeed);

        // プレイヤーのいる方へ、1回分だけ近づく
        Vector2 targetPos = target.position;
        Vector2 next = Vector2.MoveTowards(rb.position, targetPos, speed * Time.fixedDeltaTime);
        rb.MovePosition(next);

        // 進む向きに顔を向ける（左右反転）
        if (spriteRenderer != null) spriteRenderer.flipX = targetPos.x < rb.position.x;
    }

    // 何かにぶつかった瞬間に呼ばれる
    void OnCollisionEnter2D(Collision2D collision)
    {
        // ぶつかった相手がプレイヤーならゲームオーバー
        if (collision.gameObject.GetComponent<PlayerController>() == null) return;

        GameManager gameManager = FindFirstObjectByType<GameManager>();
        if (gameManager != null) gameManager.GameOver();
    }
}

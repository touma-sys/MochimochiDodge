using UnityEngine;
using UnityEngine.InputSystem; // このプロジェクトは新しい Input System を使う設定

// マウスカーソルを追いかけるプレイヤー（2D用）
// Rigidbody2D で動かすので、BoxCollider2D の壁にぶつかると止まる
// にんじんを取ると、少しの間だけ速くなる
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("ふだんの速さ（1秒に進める距離）")]
    public float moveSpeed = 5f;

    [Header("にんじん1本で増える速さ")]
    public float boostStep = 2f;

    [Header("速さの上限")]
    public float maxSpeed = 9f;

    [Header("スピードUPが続く秒数")]
    public float boostDuration = 3f;

    private float boostAmount;    // 今、上乗せされている速さ
    private float boostTimeLeft;  // スピードUPの残り時間

    private Rigidbody2D rb;
    private Camera mainCamera;

    // スピードUPの残り時間の割合（1 → 0）。画面のリング表示に使う
    public float BoostRatio
    {
        get { return boostDuration > 0f ? Mathf.Clamp01(boostTimeLeft / boostDuration) : 0f; }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    // にんじんを取ったときに呼ばれる
    public void AddBoost()
    {
        // 速さを上乗せする。ただし上限（maxSpeed）は超えない
        boostAmount = Mathf.Min(boostAmount + boostStep, maxSpeed - moveSpeed);
        // 残り時間を満タンに戻す
        boostTimeLeft = boostDuration;
    }

    void Update()
    {
        if (boostTimeLeft > 0f)
        {
            boostTimeLeft -= Time.deltaTime;
            if (boostTimeLeft <= 0f) boostAmount = 0f; // 時間切れで元の速さに戻る
        }
    }

    // 物理で動かすものは FixedUpdate に書く
    void FixedUpdate()
    {
        if (Mouse.current == null) return;

        // マウスの画面上の位置 → ゲーム内（ワールド）の位置に変換
        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector2 target = mainCamera.ScreenToWorldPoint(screenPos);

        // 今の位置から目的地へ、1回分だけ近づく
        float speed = moveSpeed + boostAmount;
        Vector2 next = Vector2.MoveTowards(rb.position, target, speed * Time.fixedDeltaTime);

        // transform を直接書きかえず、Rigidbody2D に動かしてもらう（＝壁で止まる）
        rb.MovePosition(next);
    }
}

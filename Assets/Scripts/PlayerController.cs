using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // publicな変数
    [Header("移動速度")]
    public float moveSpeed = 5.0f;
    [Header("ジャンプ力")]
    public float jumpForce = 8.0f;
    [Header("重力")]
    public float gravity = 20.0f;
    [Header("地面の判定")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    [Header("敵を踏んだ時のバウンド力")]
    public float bounceForce = 6.0f;

    // privateな変数
    private float velocityY = 0f;
    // アニメーション
    private bool isGrounded = false;
    private bool isFacingRight = true;
    private bool jumpInput = false;
    private Animator anim;

    private GameDirector gameDirector;

    private float moveX_input;

    private Vector2 screenBounds;
    private float playerWidth;
    private float playerHeight;

    void Start()
    {

        anim = GetComponent<Animator>();
        this.gameDirector = FindFirstObjectByType<GameDirector>();

        // プレイヤーが画面外に出ないようにする
        // 画面の右上のワールド座標を取得
        screenBounds = Camera.main.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, Camera.main.transform.position.z));
        // プレイヤーの幅と高さを取得（コライダーの半分）
        playerWidth = transform.GetComponent<SpriteRenderer>().bounds.extents.x;
        playerHeight = transform.GetComponent<SpriteRenderer>().bounds.extents.y;
    }

    void Update()
    {
        // 地面にいるときにジャンプキーが押されたのを検知
        moveX_input = Input.GetAxisRaw("Horizontal");
        if (isGrounded && Input.GetButtonDown("Jump"))
            {
                jumpInput = true;
            }

        anim.SetFloat("Speed", Mathf.Abs(moveX_input));
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetFloat("VelocityY", velocityY);

        // 向きの反転
        if (moveX_input > 0 && !isFacingRight) Flip();
        else if (moveX_input < 0 && isFacingRight) Flip();
    }

    void FixedUpdate()
    {
        // 接地判定
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // 左右移動
        Vector2 movement = new Vector2(moveX_input * moveSpeed, 0);

        if (moveX_input > 0 && !isFacingRight) Flip();
        else if (moveX_input < 0 && isFacingRight) Flip();

        // ジャンプと重力
        if (isGrounded)
        {
            // ジャンプ入力を最優先でチェック
            if (jumpInput)
            {
                velocityY = jumpForce;
                jumpInput = false;
            }
            else if (velocityY <= 0)
            {
                // ジャンプしないなら、Y軸の速度をリセットする（念のため）
                velocityY = 0f;
            }
        }
        else // 空中にいるとき
        {
            // 重力を適用
            velocityY -= gravity * Time.fixedDeltaTime;
        }

        // 計算した垂直速度をAnimatorのVelocityYパラメータに送る
        anim.SetFloat("VelocityY", velocityY);


        // 最終的な移動処理
        transform.Translate(new Vector2(movement.x, velocityY) * Time.fixedDeltaTime);
    }

    void LateUpdate()
    {
        // 現在のプレイヤーの座標を取得
        Vector3 viewPos = transform.position;

        // X座標が画面の境界を超えないように制限する
        viewPos.x = Mathf.Clamp(viewPos.x, screenBounds.x * -1 + playerWidth, screenBounds.x - playerWidth);

        // Y座標が画面の境界を超えないように制限する
        viewPos.y = Mathf.Clamp(viewPos.y, screenBounds.y * -1 + playerHeight, screenBounds.y - playerHeight);

        // 制限した座標をプレイヤーの位置として再設定
        transform.position = viewPos;
    }

    //プレイヤーの反転
    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    //敵との衝突判定
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 衝突した相手のタグが「Enemy」なら
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // 衝突した点の情報を取得。衝突面の法線ベクトルをチェック。
            if (collision.contacts[0].normal.y > 0.5f)
            {
                // 上から踏んだ場合の処理

                // 敵を倒す（ダメージはナシ）
                collision.gameObject.GetComponent<BirdController>().Defeated();
                velocityY = bounceForce;
            }
            else
            {
                // ぶつかった敵のスクリプトから攻撃力を取得
                int damage = collision.gameObject.GetComponent<BirdController>().attackDamage;

                // HPを減らす
                this.gameDirector.DecreaseHp(damage);

                //敵を破壊する
                collision.gameObject.GetComponent<BirdController>().Defeated();
            }
        }
    }
    
    //デバッグ用
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
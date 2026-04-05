using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    [Header("重力設定")]
    public float fallMultiplier = 4f;    // 落下時の重力倍率
    public float lowJumpMultiplier = 6f; // ボタン離した時の重力倍率（大きいほど小ジャンプが低い）

    [Header("接地判定")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    [Header("落下死")]
    public float killY = -5f;

    [Header("アニメーション")]
    public Sprite idleSprite;
    public Sprite walk1Sprite;
    public Sprite walk2Sprite;
    public Sprite jumpSprite;
    public Sprite deathSprite;
    public float walkAnimSpeed = 0.15f;

    [Header("入力")]
    public InputActionAsset inputActions;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isGrounded;
    private bool isFacingRight = true;
    private bool isDead;
    private bool isPoweredUp;
    private Vector3 normalScale;
    private float invincibleTimer;
    private float blinkTimer;

    private InputAction moveAction;
    private InputAction jumpAction;
    private float moveInput;

    // タッチ操作用
    private float touchMoveInput;
    private bool touchJumpRequest;
    private bool touchJumpHeld;

    // アニメーション用
    private float walkTimer;
    private bool walkFrame;

    void Awake()
    {
        if (inputActions == null)
        {
            moveAction = new InputAction("Move", InputActionType.Value);
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            moveAction.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            jumpAction = new InputAction("Jump", InputActionType.Button);
            jumpAction.AddBinding("<Keyboard>/space");
        }
        else
        {
            var playerMap = inputActions.FindActionMap("Player");
            moveAction = playerMap.FindAction("Move");
            jumpAction = playerMap.FindAction("Jump");
        }
    }

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        normalScale = transform.localScale;
    }

    void Update()
    {
        if (isDead) return;

        // 落下死判定
        if (transform.position.y < killY)
        {
            Die();
            return;
        }

        // 接地判定
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // 左右移動（キーボード + タッチ）
        float keyInput = moveAction.ReadValue<Vector2>().x;
        moveInput = Mathf.Abs(keyInput) > 0.1f ? keyInput : touchMoveInput;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // 向きの反転
        if (moveInput > 0 && !isFacingRight)
            Flip();
        else if (moveInput < 0 && isFacingRight)
            Flip();

        // ジャンプ（キーボード or タッチ）
        bool jumpPressed = jumpAction.WasPressedThisFrame() || touchJumpRequest;
        touchJumpRequest = false;

        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            SoundManager.Instance?.PlayJump();
        }

        // --- 重力調整（落下時に重くする） ---
        if (rb.linearVelocity.y < 0)
        {
            // 落下中：重力を強くしてストンと落ちる
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !jumpAction.IsPressed() && !touchJumpHeld)
        {
            // 上昇中にボタン離した：小ジャンプになる
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }

        // --- 無敵時間の点滅 ---
        if (invincibleTimer > 0)
        {
            invincibleTimer -= Time.deltaTime;
            blinkTimer += Time.deltaTime;
            sr.enabled = blinkTimer % 0.1f < 0.05f;
            if (invincibleTimer <= 0)
            {
                sr.enabled = true;
                // 全レイヤーとの衝突を復帰
                Physics2D.IgnoreLayerCollision(gameObject.layer, 0, false);
            }
        }

        // --- アニメーション ---
        UpdateAnimation();
    }

    void UpdateAnimation()
    {
        if (sr == null) return;

        if (!isGrounded)
        {
            // 空中：ジャンプポーズ
            if (jumpSprite != null)
                sr.sprite = jumpSprite;
        }
        else if (Mathf.Abs(moveInput) > 0.1f)
        {
            // 歩き：フレーム切り替え
            walkTimer += Time.deltaTime;
            if (walkTimer >= walkAnimSpeed)
            {
                walkTimer = 0f;
                walkFrame = !walkFrame;
            }
            var sprite = walkFrame ? walk1Sprite : walk2Sprite;
            if (sprite != null)
                sr.sprite = sprite;
        }
        else
        {
            // 待機
            if (idleSprite != null)
                sr.sprite = idleSprite;
            walkTimer = 0f;
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // 死亡スプライトに切り替え
        if (sr != null && deathSprite != null)
            sr.sprite = deathSprite;

        // 敵との当たり判定を無効化
        var col = GetComponent<BoxCollider2D>();
        if (col != null) col.enabled = false;

        // 上に跳ねてから落ちていく演出
        rb.linearVelocity = new Vector2(0, 8f);
        rb.gravityScale = 3f;

        SoundManager.Instance?.PlayDeath();
        GameManager.Instance.PlayerDied();
    }

    // 外部（敵など）から呼ばれる
    public void Kill()
    {
        // 無敵中はダメージ無効
        if (invincibleTimer > 0) return;

        if (isPoweredUp)
        {
            // パワーアップ中 → 小さくなって2秒無敵
            isPoweredUp = false;
            float dir = isFacingRight ? 1f : -1f;
            transform.localScale = new Vector3(normalScale.x * dir, normalScale.y, 1f);
            invincibleTimer = 2f;
            blinkTimer = 0f;
            // 敵(Defaultレイヤー)との衝突を無効化
            Physics2D.IgnoreLayerCollision(gameObject.layer, 0, true);
            SoundManager.Instance?.PlayDamage();
        }
        else
        {
            Die();
        }
    }

    public void PowerUp()
    {
        if (isPoweredUp) return;
        isPoweredUp = true;
        // デカくなる
        float dir = isFacingRight ? 1f : -1f;
        transform.localScale = new Vector3(normalScale.x * dir * 1.4f, normalScale.y * 1.4f, 1f);
    }

    // --- タッチ操作用の公開メソッド ---

    public void SetTouchMove(float value)
    {
        touchMoveInput = value;
    }

    public void TouchJump()
    {
        touchJumpRequest = true;
    }

    public void SetTouchJumpHeld(bool held)
    {
        touchJumpHeld = held;
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        float size = isPoweredUp ? 1.4f : 1f;
        float dir = isFacingRight ? 1f : -1f;
        transform.localScale = new Vector3(normalScale.x * dir * size, normalScale.y * size, 1f);
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
}

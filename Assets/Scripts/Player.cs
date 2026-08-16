using System;
using Cysharp.Threading.Tasks;
using UniRx;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{

    [Header("PlayerStatus")]
    public float moveSpeed = 3f;
    public float jumpPower = 5f;

    public int score = 0;

    [Header("KeyConfig")]
    public KeyCode LeftKey = KeyCode.A;
    public KeyCode RightKey = KeyCode.D;
    public KeyCode jumpKey = KeyCode.Space;
    public KeyCode actKey = KeyCode.F;

    [Header("Other")]
    [SerializeField] Transform groundCheck;
    [SerializeField] Transform wallCheck;
    public Camera followCamera;
    [SerializeField] private bool followX = true;
    [SerializeField] private bool followY = false;
    [SerializeField] private bool followZ = false;

    [SerializeField] LayerMask layer;
    [SerializeField] float checkWidth = 0.05f;
    [SerializeField] float checkHeight = 0.9f;

    [Header("Jump Feel")]
    [SerializeField] float fallGravityMultiplier = 2.2f;
    [SerializeField] float lowJumpGravityMultiplier = 2.8f;
    [SerializeField] float maxFallSpeed = 14f;

    [Header("Sprite Animation")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] moveSprites;
    [SerializeField] private float moveAnimationFrameSeconds = 0.08f;

    private int moveAnimationIndex;
    private float moveAnimationTimer;

    bool facingRight = true;

    Rigidbody2D rb;

    private Vector3 cameraOriginPosition;
    private Vector3 cameraFollowOffset;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        // 高速落下時の地形すり抜けを抑える
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        if (followCamera == null)
        {
            followCamera = GetComponentInChildren<Camera>(true);
        }

        if (followCamera != null)
        {
            cameraOriginPosition = followCamera.transform.position;
        }
    }
    bool canControl = false;

    void Start()
    {
        // ゲーム状態監視
        GameManager.Instance.State
            .Subscribe(state =>
            {
                canControl = state == GameManager.GameState.Playing;
            })
            .AddTo(this);


        // 入力
        Observable.EveryUpdate()
            .Subscribe(_ =>
            {
                if (!canControl)
                {
                    return;
                }

                UpdateInput();
            })
            .AddTo(this);


        // 移動
        Observable.EveryFixedUpdate()
            .Subscribe(_ =>
            {
                if (!canControl)
                {
                    return;
                }

                // if (!isGround())
                // {
                //     FallSave();
                // }

                ApplyBetterJumpPhysics();

                Move();
            })
            .AddTo(this);
    }

    float moveInput;

    void UpdateInput()
    {
        moveInput = 0f;

        if (Input.GetKey(LeftKey))
        {
            moveInput -= 1f;
        }

        if (Input.GetKey(RightKey))
        {
            moveInput += 1f;
        }

        if (Input.GetKeyDown(jumpKey) && isGround())
        {
            Jump();
        }

        if (Input.GetKeyDown(actKey))
        {
            Act();
        }
    }

    void Move()
    {
        if (moveInput > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && facingRight)
        {
            Flip();
        }
        float horizontalInput = moveInput;

        if (canMove())
        {
            // 壁に接触しているときは横移動を停止して押し戻し挙動を防ぐ
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            UpdateMoveAnimation(false);
            return;
        }

        if (!isGround()) horizontalInput *= 0.5f;

        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
        UpdateMoveAnimation(Mathf.Abs(horizontalInput) > 0.05f && isGround());
    }

    void UpdateMoveAnimation(bool isMoving)
    {
        if (spriteRenderer == null || moveSprites == null || moveSprites.Length == 0)
        {
            return;
        }

        if (!isMoving)
        {
            moveAnimationTimer = 0f;
            moveAnimationIndex = 0;
            spriteRenderer.sprite = moveSprites[0];
            return;
        }

        moveAnimationTimer += Time.deltaTime;
        if (moveAnimationTimer < moveAnimationFrameSeconds)
        {
            return;
        }

        moveAnimationTimer = 0f;
        moveAnimationIndex = (moveAnimationIndex + 1) % moveSprites.Length;
        spriteRenderer.sprite = moveSprites[moveAnimationIndex];
    }

    void LateUpdate()
    {
        if (followCamera == null)
        {
            return;
        }

        Vector3 targetPosition = cameraOriginPosition + cameraFollowOffset;

        if (followX)
        {
            targetPosition.x = transform.position.x;
        }

        if (followY)
        {
            targetPosition.y = transform.position.y;
        }
        else
        {
            targetPosition.y = cameraOriginPosition.y + cameraFollowOffset.y;
        }

        if (followZ)
        {
            targetPosition.z = transform.position.z;
        }
        else
        {
            targetPosition.z = cameraOriginPosition.z + cameraFollowOffset.z;
        }

        followCamera.transform.position = targetPosition;
    }

    public void AddCameraOffset(Vector3 offset)
    {
        cameraFollowOffset += offset;
    }

    void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpPower);
    }

    void Act()
    {
        Vector2 boxCenter = wallCheck.position;
        Vector2 boxSize = new(0.75f, 0.5f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f);

        foreach (Collider2D hit in hits)
        {
            ActObject actObject = hit.GetComponent<ActObject>();
            if (actObject != null)
            {
                actObject.ActPlayer(this);
            }
        }
    }

    public void DoEffect(itemEffect item)
    {
        if (item == null)
        {
            return;
        }

        int sc = Mathf.Max(0, item.score);
        score += sc;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ApplyTreasure(item, sc);
        }

        item.itemEf(this);
    }

    public void DoEffect(itemEffect item, int sc)
    {
        DoEffect(item);
    }

    // void FallSave()
    // {
    //     Vector2 boxCenter = groundCheck.position;
    //     Vector2 boxSize = new(0.5f, 0.75f);
    //     Collider2D[] hits = Physics2D.OverlapBoxAll(boxCenter, boxSize, 0f);

    //     foreach (Collider2D hit in hits)
    //     {
    //         if (((1 << hit.gameObject.layer) & layer.value) != 0)
    //         {
    //             rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0);
    //         }
    //     }
    // }

    void ApplyBetterJumpPhysics()
    {
        Vector2 velocity = rb.linearVelocity;
        float gravity = Physics2D.gravity.y * rb.gravityScale;

        // 下降中は重力を強めてストンと落とす
        if (velocity.y < 0f)
        {
            velocity.y += gravity * (fallGravityMultiplier - 1f) * Time.fixedDeltaTime;
        }
        // ジャンプボタンを離した上昇中は早めに減速
        else if (velocity.y > 0f && !Input.GetKey(jumpKey))
        {
            velocity.y += gravity * (lowJumpGravityMultiplier - 1f) * Time.fixedDeltaTime;
        }

        // 最高落下速度を制限して挙動を安定化
        velocity.y = Mathf.Max(velocity.y, -maxFallSpeed);

        rb.linearVelocity = velocity;
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    bool isGround()
    {
        Vector2 boxCenter = groundCheck.position;
        Vector2 boxSize = new(checkHeight, checkWidth);
        return Physics2D.OverlapBox(boxCenter, boxSize, 0f, layer);
    }

    bool canMove()
    {
        Vector2 boxCenter = wallCheck.position;
        Vector2 boxSize = new(checkWidth, checkHeight);
        return Physics2D.OverlapBox(boxCenter, boxSize, 0f, layer);
    }


    void OnDrawGizmosSelected()
    {
        if (groundCheck == null || wallCheck == null)
        {
            return;
        }

        Gizmos.color = Color.red;
        Vector3 groundBoxCenter = groundCheck.position;
        Vector3 groundBoxSize = new(checkHeight, checkWidth, 0f);
        Gizmos.DrawWireCube(groundBoxCenter, groundBoxSize);

        Gizmos.color = Color.blue;
        Vector3 wallBoxCenter = wallCheck.position;
        Vector3 wallBoxSize = new(checkWidth, checkHeight, 0f);
        Gizmos.DrawWireCube(wallBoxCenter, wallBoxSize);

        Gizmos.color = Color.yellow;
        Vector3 actBoxCenter = wallCheck.position;
        Vector3 actBoxSize = new(0.75f, 0.5f, 0f);
        Gizmos.DrawWireCube(actBoxCenter, actBoxSize);

        // Gizmos.color = Color.green;
        // Vector3 savaBoxCenter = groundCheck.position;
        // Vector3 saveBoxSize = new(0.5f, 0.75f, 0f);
        // Gizmos.DrawWireCube(savaBoxCenter, saveBoxSize);
    }
}

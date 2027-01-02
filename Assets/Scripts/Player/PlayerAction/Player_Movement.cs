using UnityEngine;

public class Player_Movement : MonoBehaviour
{
    private Animator anim;

    // standard movement
    public float speed = 6;
    public float jumpPower = 14;

    float vx = 0;
    public static bool leftFlag = false;
    public static bool groundFlag = false;
    // dash
    public float dashVelocity;
    public float dashCooldown;
    public float formConversion_Cooldown = 3f;
    
    public float D_time; // Dash time
    float F_time; // FormConversion time
    bool Can_dash = true;
    public static bool Can_formConversion = true;
    public static bool dashAction = false;
    float dashSpeed;

    // 폼 변환
    public static bool formConversion = false; //false는 검, true는 총.

    public static bool jumpAction = false; 

    // 넉백
    private float knockbackTimer = 0;

    Rigidbody2D rbody;
    [SerializeField] private SpriteRenderer spriteRenderer;

    void Start()
    {
        anim = GetComponentInChildren<Animator>();
        rbody = GetComponent<Rigidbody2D>();
        rbody.constraints = RigidbodyConstraints2D.FreezeRotation;

        vx = 0;
        leftFlag = false;
        groundFlag = false;

        D_time = 0;
        F_time = 0;
        Can_dash = true;
        Can_formConversion = true;
        dashAction = false;
        dashSpeed = 0;
    }

    void Update()
    {   
        if (PlayerDead.isDead) return;

        if (Input.GetKeyDown("space") && groundFlag) //dash나 slash 중 space를 누르면 dash나 slash가 끝난 후 작동하는 기능
        {
            jumpAction = true;
        }
        if (jumpAction && !dashAction && !Slash.slashAction)
        {
            Jump();
        }

        vx = 0;
        // if (dashAction)
        // {
            
        // }
        // else
        if (!Slash.slashAction)
        {
            if (!dashAction)
            {
                // standard movement
                if (Input.GetKey("d"))
                {
                    vx = speed;
                    leftFlag = false;
                }
                if (Input.GetKey("a"))
                {
                    vx = -speed;
                    leftFlag = true;
                }

                if (knockbackTimer <= 0)
                {
                    knockbackTimer = 0;
                    if (formConversion) // 총 쏘는 동안 느리게 이동
                    {
                        if (Input.GetMouseButton(0) && ShotBullet.BulletNumber > 0)
                        {
                            rbody.linearVelocity = new Vector2(0.5f * vx, rbody.linearVelocity.y); 
                        }
                        else
                        {
                            rbody.linearVelocity = new Vector2(vx, rbody.linearVelocity.y);   
                        }
                    }
                    else
                    {
                        rbody.linearVelocity = new Vector2(vx, rbody.linearVelocity.y);
                    }
                }
                else
                {
                    knockbackTimer -= Time.deltaTime;
                }
                spriteRenderer.flipX = leftFlag;
            }
        }

        if (Can_dash && !Slash.slashAction)
        {
            if (Input.GetKeyDown("left shift")) // dash 키 입력 감지
            {
                Can_dash = false;
                dashAction = true;

                if (leftFlag == false)
                {
                    dashSpeed = dashVelocity;
                }
                else
                {
                    dashSpeed = -dashVelocity;
                }
            }

            D_time = 0;
        }

        if (!Can_dash) // dash 시간 계산
        {
            D_time += Time.deltaTime;

            if (D_time >= dashCooldown)
            {
                Can_dash = true;
            }
        }
        
        //form Conversion
        if (Can_formConversion)
        {
            if (Input.GetKeyDown("f"))
            {
                Can_formConversion = false;
                formConversion = !formConversion;
                ShotBullet.BulletNumber = 30;

                if (formConversion)
                {
                    Debug.Log("모드 변환: 원거리 살상");
                }
                else
                {
                    Debug.Log("모드 변환: 근접 살상");
                }
            }

            F_time = 0;
        }
        else
        {
            F_time += Time.deltaTime;
            if (F_time >= formConversion_Cooldown)
            {
                F_time = 0;
                Can_formConversion = true;
            }
        }

        // Running Animation
        bool isRunning = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.A);
        anim.SetBool("IsRun", isRunning || dashAction);
        
        if (isRunning || dashAction)
        {
            spriteRenderer.gameObject.transform.localScale = new Vector3(0.6f, 0.6f, 1f);
        }
        else
        {
            spriteRenderer.gameObject.transform.localScale = new Vector3(0.45f, 0.45f, 1f);
        }
    }

    void FixedUpdate()
    {
        if (dashAction)
        {
            rbody.linearVelocity = new Vector2(dashSpeed, 0);
            dashSpeed *= 0.9f;
        }

        if (leftFlag == false)
        {
            if (dashSpeed < 10)
            {
                dashAction = false;
                dashSpeed = dashVelocity;
            }
        }
        else
        {
            if (dashSpeed > -10)
            {
                dashAction = false;
                dashSpeed = -dashVelocity;
            }
        }
    }

    void Jump()
    {
        jumpAction = false;
        rbody.linearVelocity = new Vector2(rbody.linearVelocity.x, 0);
        rbody.AddForce(new Vector2(0, jumpPower), ForceMode2D.Impulse);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Floor"))
        {
            groundFlag = true;
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Floor"))
        {
            groundFlag = false;
        }
    }

    public void Knockback()
    {
        knockbackTimer = 0.05f;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.VisualScripting;

public class PlayerControl : MonoBehaviour
{
    


    public Rigidbody2D player;
    public Animator animator;

    [Header("Ataque")]
    public GameObject parryCone;

    [Header("Efectos de partículas")]
    public ParticleSystem runningSmokePS;

    [Header ("Movimiento")]
    public float moveSpeed = 5f;
    public float hMovement;
    public float vMovement;
    bool frontRight=true;
    public bool isFlipped=false;
    public bool isWalking=false;

    [Header("Dash")]
    public float dashSpeed= 10f;
    public float dashActiveTime = 0.1f;
    public float dashCooldownTimer = 5f;
    public bool dashing;
    public bool dashavailable=true;
    public TrailRenderer trailRenderer;



    [Header("Salto y Slide")]
    //SFX
    public bool jumpPerformed;
    //salto
    public float jumpForce=10f;
    public float jumpForceOriginal = 10f;
    public bool isGrounded;
    public Transform isGroundedBoxPos;
    public Vector2 isGroundedBoxSize = new Vector2(0.5f,0.5f);
    public LayerMask groundLayer;
    //DobleSalto
    public int jumpCounter=3;
    public int availableJumps;
    public bool jumpBool;
    //Slide
    public Transform isWallSlidingBoxPos;
    public Vector2 isWallSlidingBoxSize = new Vector2(0.5f,0.5f);
    public LayerMask wallLayer;
    public float wallSlidingSpeed;
    public bool isSliding;
    //WallJump
    private InputAction climbAction
        ;
    public Vector2 wallJumpForce = new Vector2 (20f,10f );
    public float wallJumpDir;
    public int isOnWall =0;
    public float wallJumpTime = 1f;
    public float wallJumpAvailable=0f;
    public bool wallJumping;
    //Climbing
    public float direction = 0f;
    public float climbSpeed= 5f;
    public bool climbing;
    public float climbingTimer;
    public float initialClimbTime = 3f;


    [Header("parry")]
    public float parryknockback= 1f;
    public bool isParrying=false;



    [Header("Gravedad")]
    public float mass;
    public float terminalVelocity;
    public float gravity;

    [Header("Manager Mochila")]
    public BackpackHandler Backpack;
    public bool isBackpackFull;


    void Start()
    {
        climbing = false;
        dashavailable = true;
       
    }

     void Awake()
    {
        
        climbAction = new InputAction(type: InputActionType.Button, binding: "<Keyboard>/k");
        climbAction.performed += ClimbAvailable;
        climbAction.canceled += ClimbAvailable;
        climbAction.Enable();
        
    }

    void Update()
    {
        animator.SetFloat("fallVel", player.linearVelocity.y);
        animator.SetFloat("velMagnitude", player.linearVelocity.magnitude);
        animator.SetBool("isOnWall", isSliding);
        if (dashing)
        {
            return; //aquí quiero que no cambie la dirección pero que las animaciones sigan activas.
        }
        IsGrounded();
        Gravity();
        ParryKnockback();
        WallSlide();
        RotateParryObject();
        Climbing();
        BackpackHandler();
        WalkChecker();
        
        if(WallChecker())
        {
            wallJumping=false;
            wallJumpDir = -transform.localScale.x;
            wallJumpAvailable =wallJumpTime;
            

            CancelInvoke(nameof(CancelWallJump));
            
        }
        else if(wallJumpAvailable>0f)
        {
            wallJumpAvailable -= Time.deltaTime;
        }
        
        if(!wallJumping)
        {
            player.linearVelocity = new Vector2(hMovement*moveSpeed,player.linearVelocity.y);
            RotateCharacter();
        }

       
        if (!isParrying && !wallJumping)
        {
            player.linearVelocity = new Vector2(hMovement * moveSpeed, player.linearVelocity.y);
            RotateCharacter();
            RotateParryObject();
        }


        //BackpackHandler
        isBackpackFull = Backpack.backpackFull;
        
   
        
    }
    public void BackpackHandler()
    {
        if (isBackpackFull)
        {
            jumpForce = jumpForceOriginal / 2;
        }
        else if (isBackpackFull == false)
        {
            jumpForce = jumpForceOriginal;
        }
    }
    public void ParryKnockback()
    {
       
    
        if(isParrying)
        {
        //transform.Translate(Vector3.right * -parryknockback);

        player.linearVelocity = new Vector2(5,0);
        }
    
    }

    
    public void Move(InputAction.CallbackContext context)
    {
            
            if(!isParrying)
            {
                hMovement = context.ReadValue<Vector2>().x;
                vMovement = context.ReadValue<Vector2>().y;
            } 

    }

    public void WalkChecker()
    {
        if (hMovement!=0 && isGrounded==true)
        {
            isWalking = true;
        }
        else if(hMovement==0 )
        {
            isWalking = false;
        }
    }

    public void Dash(InputAction.CallbackContext context)
    {
        Debug.Log("dash performed");
        if (context.performed && dashavailable)
        {
            StartCoroutine(DashAction());
        }
        
    }

    private IEnumerator DashAction()
    {
        dashavailable = false;
        dashing = true;

        trailRenderer.emitting = true;
        float dashDirection = frontRight ? 1f : -1f; // para cambiar automáticamente la dirección
        player.linearVelocity=new Vector2 (dashDirection * dashSpeed,player.linearVelocity.y);

        yield return new WaitForSeconds(dashActiveTime);

        player.linearVelocity = new Vector2(0f, player.linearVelocity.y);

        dashing = false;
        trailRenderer.emitting=false;
        dashavailable = true;

    }

    public void Jump(InputAction.CallbackContext context)
    {
        if(availableJumps>0)
        {
            if(context.performed)
            {
                player.linearVelocity = new Vector2(player.linearVelocity.x, jumpForce );
                availableJumps = availableJumps-1;
                runningSmokePS.Play();
                animator.SetTrigger("Jump");
                jumpBool = true;
                //Debug.Log("Iniciado");
            }
            else if (context.canceled)
            {
                player.linearVelocity = new Vector2(player.linearVelocity.x, player.linearVelocity.y * 0.5f);
                availableJumps = availableJumps-1;
                animator.SetTrigger("Jump");
                jumpBool = false;
                //Debug.Log("Cancelado");
            }
        }
        
        if(context.performed && wallJumpAvailable > 0f)
        {
            if(isSliding==true)
            {
                wallJumping= true;
                
                player.linearVelocity =new Vector2(wallJumpDir*wallJumpForce.x, wallJumpForce.y) ;
                wallJumpAvailable=0;
                animator.SetTrigger("Jump");
                runningSmokePS.Play();
                jumpBool = true;

            StartCoroutine(CancelWallJump());


            if(transform.localScale.x != wallJumpDir)
            {
                frontRight=!frontRight; //Para intercambiar entre falso y verdadero, en lugar de dos ifs con valores deiferentes.
                Vector3 scale = transform.localScale; // para escalar al rev�s y no rotar.
                scale.x *= -1f;
                transform.localScale = scale;
                    jumpBool = false;
            }
            //StartCoroutine(wallJumpAvailability());
            }
            
        }
        
    }

    public void ClimbAvailable(InputAction.CallbackContext context)
    {

        if (context.phase==InputActionPhase.Performed && WallChecker() && climbingTimer > 0f)

        {

            
                climbing = true;
                //Debug.Log("Climb");
            
            




        }
        else if (context.phase == InputActionPhase.Canceled)
        {
            climbing = false;
            //Debug.Log("CancelingClimb");

        }




    }

    public void Climbing()
    {
        if (WallChecker() && climbing == true)
        {
            if (Input.GetKey(KeyCode.W) /*|| Input.GetButton("DPadUP")*/)
            {

                direction = 1f;
                player.linearVelocity = new Vector2(player.linearVelocity.x, direction * climbSpeed);

                //Debug.Log("Escalando");


            }
            if (Input.GetKey(KeyCode.S) /*|| Input.GetButton("DPadDOWN")*/)
            {
                //Debug.Log("Escalando Arribas");
                direction = -1f;
                player.linearVelocity = new Vector2(player.linearVelocity.x, direction * climbSpeed);

                //Debug.Log("Escalando");


            }
        }
        if (climbing == true && climbingTimer > 0)
        {
            climbingTimer = climbingTimer - Time.deltaTime;
            jumpBool = false;
        }
        if (climbingTimer < 0 || !WallChecker())
        {
            climbing = false;
        }


    }

    public void IsGrounded()
    {
        
        if(Physics2D.OverlapBox(isGroundedBoxPos.position, isGroundedBoxSize, 0, groundLayer))
        {
            availableJumps = jumpCounter;
            isGrounded= true;
            isOnWall=0;
            climbingTimer = initialClimbTime;
            climbing = false;
            jumpBool = false;
        }
        else
        {
            isGrounded=false;
        }
    }

  
    private bool WallChecker()
    {
        isOnWall=1;

        return Physics2D.OverlapBox(isWallSlidingBoxPos.position, isWallSlidingBoxSize, 0, wallLayer);
        
        
    }
    

    private void WallSlide()
    {
         if(!isGrounded & WallChecker() & hMovement != 0)
        {
            //Debug.Log("Is sliding");
            player.linearVelocity = new Vector2(player.linearVelocity.x,Mathf.Max(player.linearVelocity.y,-wallSlidingSpeed));
            StartCoroutine(wallJumpAvailability());
            isSliding=true;
        }
        else
        {
            isSliding=false;
        }
    }
    IEnumerator CancelWallJump()
    {
       yield return new WaitForSecondsRealtime(wallJumpTime);
            wallJumping=false;
    }
    public void RotateCharacter()
    {
        if(frontRight && hMovement <0 || !frontRight && hMovement > 0 )
        {
            frontRight=!frontRight;
            //isFlipped=!isFlipped;
            Vector3 scale = transform.localScale; 
            scale.x *= -1f;
            transform.localScale = scale;
            RotateParryObject();
            if(player.linearVelocity.y ==0)
            {
                runningSmokePS.Play();
            }
            
        }
    }
    public void RotateParryObject()
    {
        if( hMovement <0 ||  hMovement > 0 )
        {
            isFlipped=!isFlipped;
        }
        
    }

    private void Gravity()
    {
        if(player.linearVelocity.y <0)
        {
            player.gravityScale= mass*gravity;
            player.linearVelocity = new Vector2(player.linearVelocity.x, Mathf.Max(player.linearVelocity.y, -terminalVelocity));
        }
        if(climbing)
        {
            player.linearVelocity = new Vector2(player.linearVelocity.x, player.linearVelocity.y);
        }
        else
        {
            player.gravityScale = mass;
            
        }
    }



    IEnumerator wallJumpAvailability()
    {

            yield return new WaitForSecondsRealtime(0.75f);
      
        
    }
}


//using UnityEngine;

//public class PlayerController : MonoBehaviour
//{
//    // Start is called once before the first execution of Update after the MonoBehaviour is created

//    private CharacterController _characterController;

//    public float MovementSpeed =10f ,JumpForce, HorizontalJumpForce, NegaJumpForce, Gravity= -60f;

//    public float _verticalVelocity;
//    public float _horizontalVelocity;
//    public float _climbspeed;
    
//    //private float holdTimer=0f;
//    public float maxHoldTime=2f;
//    public bool isGrounded;
//    public bool isClimbable;
//    public bool isClimbableLeft;
//    public bool isClimbableRight;
//    public bool _isJumpableLeft;
//    public bool _isJumpableRight;
//    public float doubleJumpAvavilable=0f;
//    public float _climbtime;

//    float coyoteTime = 0.2f;
//    float coyoteTimer = 0f;




//    void Start()
//    {
//        //Va a buscar el componente de tipo CharacterController dentro del GameObject
//        _characterController = GetComponent<CharacterController>();
//        _climbtime=5;
//    }

//    //No regresará nada pero pedirá unn parámetro del tipo Vector 2 que se llame movementVector
//    public void Move(Vector2 movementVector)
//    {
//        //Vector3 move=transform.forward * movementVector.y + transform.right *movementVector.x;
//        Vector3 move=transform.right * movementVector.x;  
//        move = move * MovementSpeed*Time.deltaTime;
//        _characterController.Move(move);

//        _verticalVelocity = _verticalVelocity + Gravity * Time.deltaTime;
//        _horizontalVelocity = _horizontalVelocity;
//        _characterController.Move(new Vector3(_horizontalVelocity,_verticalVelocity,0)*Time.deltaTime);
//        //transform.Translate(move,0,0);

        
//    }
//    // Update is called once per frame
//    void Update()
//    {
//        if(_characterController.isGrounded)
//        {
//            isGrounded=true;   
//            doubleJumpAvavilable=0f;
//            _verticalVelocity=0.000f;
//            _horizontalVelocity=0;
//            _climbtime=5;
//            _isJumpableLeft=false;
//            _isJumpableRight=false;
//            //Gravity=-30*Time.deltaTime;
//        }
//        else
//        {
//            isGrounded=false;
//            //Gravity=-30f;
//        }

        
//        //Input de salto
//        /*
//        if(Input.GetButtonUp("Jump") && !_characterController.isGrounded && _verticalVelocity>0)
//        {

           
//            NegaJumpForce=JumpForce;
//            _verticalVelocity=JumpForce -NegaJumpForce;
            
            
//        }
//        if(Input.GetButtonUp("Jump") && !_characterController.isGrounded && _verticalVelocity>0 && isClimbable==true)
//        {

           
//            NegaJumpForce=JumpForce;
//            _verticalVelocity=JumpForce -NegaJumpForce;
            
            
//        }
//        */
//        if(Input.GetButtonDown("Jump") && !_characterController.isGrounded)
//        {
//            WallJump();
//        }

//        // Input de escalado
//        if(Input.GetKey(KeyCode.K))
//        {
//            //_climbtime =_climbtime - 1*Time.deltaTime;
//            if(isClimbable==true || isClimbableRight==true)
//            {
//                _climbtime =_climbtime - 1*Time.deltaTime;
//                Gravity=0;
//                Climb();
                
//            }
           
//        }

//        if(Input.GetKeyUp(KeyCode.K) )
//        {
//            if(isClimbable==true || isClimbableRight==true)
//            {
//                Gravity=-60;
//            }
//        }

        
//    }
//    public void OnTriggerEnter(Collider other)
//    {
//        if(other.tag=="Climbable")
//        {
//            _verticalVelocity=0;
            
//        }
//        if(other.tag=="JumpableWallLeft" || other.tag=="Climbable" )
//        {
//            _isJumpableLeft=true;
//            _isJumpableRight=false;
//        }
//        if(other.tag=="JumpableWallright" || other.tag=="ClimbableRight")
//        {
//            _isJumpableLeft=false;
//            _isJumpableRight=true;
//        }
//    }
    
//    //Usar esta lógica para los dos tipos de paredes.
//    public void OnTriggerStay(Collider other)
//    {
     

//        if(other.tag == "Climbable")
//        {
//            Debug.Log("Climbing");
//            isClimbable=true;
//            isClimbableRight=false;
//        }
//        if(other.tag =="ClimbableRight")
//        {
//            Debug.Log("ClimbingRight");
//            isClimbable=false;
//            isClimbableRight=true;
//        }
        
       
//    }   
//    public void OnTriggerExit(Collider other)
//    {
     

//        if(other.tag == "Climbable" || other.tag=="ClimbableRight")
//        {
//            isClimbable=false;
//            isClimbableRight=false;
//        }
//        Gravity=-60;
        
//    }

//    public void WallJump()
//    {
//        if(_isJumpableLeft==true)
//        {
//            _verticalVelocity = JumpForce;
//            doubleJumpAvavilable =  doubleJumpAvavilable+1;
//            _horizontalVelocity= HorizontalJumpForce;
//        }

//        if(_isJumpableRight==true)
//        {
//            _verticalVelocity = JumpForce;
//            doubleJumpAvavilable =  doubleJumpAvavilable+1;
//            _horizontalVelocity= -HorizontalJumpForce;
//        }
//    }
    
//    public void Climb()
//    {
         
//         _horizontalVelocity=0;
         

//         if(Input.GetKeyDown(KeyCode.W))
//         {
//            _verticalVelocity=_climbspeed;
//         }

         
            
//         if(Input.GetKeyDown(KeyCode.S))
//         {
//            _verticalVelocity=-_climbspeed;
//         }

//         if(Input.GetKeyUp(KeyCode.W) || Input.GetKeyUp(KeyCode.S))
//         {
//              _verticalVelocity=0;
              
//         }
//         if(_climbtime<0)
//        {
//            Gravity=-60;
//        }
       
        
//    }
    
//    //Puedo intentar hacer que la condición para que detecte las paredes. Hacer un flotante que diga
//    public void Jump()
//    {
//        if(Input.GetButton("Jump"))
//        {
//            if(_characterController.isGrounded )
//            {
//            _verticalVelocity = JumpForce;
//                doubleJumpAvavilable =  doubleJumpAvavilable+1;
//            }

               
//            if(!_characterController.isGrounded &&  isClimbable==true)
//            {
//                if(isClimbable==true)
//                {
//                    _verticalVelocity = JumpForce;
//                    doubleJumpAvavilable =  doubleJumpAvavilable+1;
//                    _horizontalVelocity= HorizontalJumpForce;
//                }

//                if(isClimbableRight=true)
//                {
//                    _verticalVelocity = JumpForce;
//                    doubleJumpAvavilable =  doubleJumpAvavilable+1;
//                    _horizontalVelocity= -HorizontalJumpForce;
//                }
                
                
//            }
            
                

//            if(doubleJumpAvavilable>0f && !_characterController.isGrounded)
//            {
//                _verticalVelocity=JumpForce;
//                doubleJumpAvavilable=0f;
//            }
            
            
//        }
      
//    }
//}

//using UnityEngine;
//using UnityEngine.InputSystem;

//public class Innput_handler : MonoBehaviour
//{
    
//    public PlayerController CharacterController;
//    private InputAction _moveAction, _jumpAction, _climbAction;
    
//    // Start is called once before the first execution of Update after the MonoBehaviour is created
//    void Start()
//    {
//        _moveAction = InputSystem.actions.FindAction("Move");
//        _jumpAction=InputSystem.actions.FindAction("Jump");
//        _climbAction=InputSystem.actions.FindAction("Sprint");

//        _jumpAction.performed += OnJumpPerformed;
//        //_climbAction.started += OnSprintPerformed;
        
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        Vector2 movementVector = _moveAction.ReadValue<Vector2>();
//        CharacterController.Move(movementVector);


//    }

//    private void OnJumpPerformed(InputAction.CallbackContext context )
//    {
//        CharacterController.Jump();
//    }
    
//    /*
//    private void OnSprintPerformed(InputAction.CallbackContext context)
//    {
        
//        CharacterController.Climb();
//        Debug.Log("Tapretandoelshift"); 
//    }
//    */
  
    
//}

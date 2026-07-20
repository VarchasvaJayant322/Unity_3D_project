using JetBrains.Annotations;
using UnityEngine;


public class characterMovement : MonoBehaviour
{   
    // variable to store character variable component 
    Animator animator;

    // variable to store optimized setter/getter parameter IDs
    int isWalkingHash;
    int isRunningHash;
    
    // varibale to store the instance of the Player's input
    PlayerInput input;

    // variable to store actions
    bool isRolling;
    bool isAttacking;

    // variables to store player input variables
    Vector2 currentMovement;
    bool movementPressed;
    bool runPressed;
    bool rollInput;
    bool attackInput;
    bool LockOnVal = false;

    // for cooldowns and queueing actions
    bool canRoll = true;
    bool canAttack = true;
    bool queuedAttack = false;
    bool attackWindow = false;

    
    //Original height of the hitbox(collider)
    float originalHitHeight;

    // variable to store the CharcaterController component
    public CharacterController controller;

    // variable to store the point empty object
    public Transform point;
    
    // create a velocity vector
    Vector3 velocity;

    // set a variable to store value of gravity
    public float gravity;

    // varibale to store the instance of the PlayerInput
    void Awake()
    {   
        // create a new instance of new input system class
        input = new PlayerInput();
 
        // set the player input values using listeners
        input.CharacterControls.Movement.performed += ctx =>
        {
            currentMovement = ctx.ReadValue<Vector2>();
            movementPressed = currentMovement.x != 0 || currentMovement.y != 0;
        };
        input.CharacterControls.Run.performed += ctx => runPressed = ctx.ReadValueAsButton();

        input.CharacterControls.Rolling.performed += ctx =>
        {
            if (canRoll)
            {
                rollInput = true;
            }
        };

        input.CharacterControls.LightAttack.performed += ctx =>
        {
            if (canAttack)
            {
                attackInput = true;
            }
        };

        input.CharacterControls.LockOn.performed += ctx => LockOnVal = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // set the animator reference
        animator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();

        // set the ID references
        isWalkingHash = Animator.StringToHash("isWalking");
        isRunningHash = Animator.StringToHash("isRunning");
        
        originalHitHeight = controller.height;
    }

    // Update is called once per frame
    void Update()
    {
        PlayerActions();

        handleRoatation();

        GravityCheck();
    }

    void handleRoatation()
    {   
        Vector3 newPosition = new Vector3(currentMovement.x,0,currentMovement.y);
        
        if(newPosition != Vector3.zero)
        {   
            Vector3 camForward = Camera.main.transform.forward;
            Vector3 camRight = Camera.main.transform.right;

            camForward.y = 0f;
            camRight.y = 0f;

        if(camForward.sqrMagnitude  > 0.01f)
            {
                Vector3 moveDir = camForward * newPosition.z + camRight * newPosition.x;
                controller.Move(moveDir * Time.deltaTime * 1.5f);
                Quaternion targetRotation = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation,Time.deltaTime * 4f);  
            }  
        }
    }
    
    void PlayerActions()
    {
        // get parameter values from animator
        bool isWalking = animator.GetBool(isWalkingHash);
        bool isRunning = animator.GetBool(isRunningHash);  

        // if movementPressed is true and the player is standing, start running
        if(movementPressed && !isWalking)
        {
            animator.SetBool(isWalkingHash,true);
        }

        // if movementPressed is false and the player is walking, stop walking
        if(!movementPressed && isWalking)
        {
            animator.SetBool(isWalkingHash,false);
        }

        // if movementPressed and runPressed is true and the character is walking, start running
        if((movementPressed && runPressed) && !isRunning)
        {
            animator.SetBool(isRunningHash,true);
        }

        // if either movementPressed or runPressed is false and the character is running, stop running
        if((!movementPressed || !runPressed) && isRunning)
        {
            animator.SetBool(isRunningHash,false);
        }

        // Rolling conditions
        if(rollInput && controller.isGrounded && !isRolling && (isWalking || isRunning) && canRoll)
        {   
            canRoll = false;
            controller.height = 1f;
            rollInput = false;
            isRolling = true; // <-- we can't spam roll when character is already rolling 
            animator.SetTrigger("Rolling");
            Invoke(nameof(rollCooldown),1.27f);                                                 
            Invoke(nameof(StopRoll),0.5f);            
        }


        if (attackInput && canAttack && !isAttacking)
        {
            isAttacking = true;
            canAttack = false;
            animator.SetTrigger("Attacking1");
            attackInput = false;
        }

        if (attackInput && isAttacking && attackWindow)
        {
            queuedAttack = true;
            attackInput = false;
        }    
    }
    
    void openComboWindow()
    {   
        attackWindow = true;
        canAttack = true; 
    }

    void checkCombo()
    {   
        if (queuedAttack && attackWindow)
        {   
            queuedAttack = false;
            attackWindow = false;
            animator.SetTrigger("Attacking2");
        }

        else
        {
            EndAttack();
        }
    }

    void EndAttack()
    {   
        canAttack = true;
        isAttacking = false;
        attackWindow = false;
        queuedAttack = false;
    }

    // For reverting the hitbox size
    void StopRoll()
        {   
            Invoke(nameof(restoreHeight),0.3f);
            isRolling = false;
        }
    
    void rollCooldown()
    {
        canRoll = true;
    }
    
    void restoreHeight()
    {
        controller.height = originalHitHeight;
    }

    void GravityCheck()
    {
        if(controller.isGrounded)
        {
            velocity.y = -2f;
        }
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void OnEnable()
    {
        // enable the character controls action map
        input.CharacterControls.Enable();
    }

    void OnDisable()
    {
        // disable the character controls action map
        input.CharacterControls.Disable();
    }
}
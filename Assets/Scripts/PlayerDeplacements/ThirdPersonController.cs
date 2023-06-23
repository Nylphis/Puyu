using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonController : MonoBehaviour
{
    //inputs fields
    private ThirdPersonActionsAsset playerActionsAsset;
    private InputAction move;

    //movement fields
    private Rigidbody rb;
    [Header("Movement values")]
    [SerializeField]
    private float movementForce = 1f;
    [SerializeField]
    private float runSpeed = 2f;
    [SerializeField]
    private float jumpForce = 5f;
    [SerializeField]
    private float maxSpeed = 5f;
    [SerializeField]
    private float fallSpeed = 5f;
    [SerializeField]
    private float groundCheckDistance = 1f;

    private float defaultSpeed;
    private Vector3 forceDirection = Vector3.zero;
    private bool isRunning = false;

    [Header("Animator reference")]
    public Animator animator;
    [Range(0f, 10f)]
    public float  blendSpeed = 1f;
    private float blendThreshold;

    // camera fields
    [Header("Cinemachine Camera Reference")]
    [SerializeField]
    private Camera playerCamera;

    private void Awake() 
    {
        //Cursor.lockState = CursorLockMode.Locked;
        defaultSpeed = movementForce;
        rb = this.GetComponent<Rigidbody>();
        playerActionsAsset = new ThirdPersonActionsAsset();
        move = playerActionsAsset.PlayerAction.Move;
    }

    //Enable or disable the PlayerAction input map
    private void OnEnable() 
    {
        playerActionsAsset.PlayerAction.Jump.started += Dojump;
        playerActionsAsset.PlayerAction.Run.started += Run;
        move = playerActionsAsset.PlayerAction.Move;
        playerActionsAsset.PlayerAction.Enable();
    }
    private void OnDisable() 
    {
        playerActionsAsset.PlayerAction.Jump.started -= Dojump;
        playerActionsAsset.PlayerAction.Run.started += Run;
        playerActionsAsset.PlayerAction.Disable();
    }

    private void Update()
    {
        //add velocity to the rigidbody
        forceDirection += move.ReadValue<Vector2>().x * GetCameraRight(playerCamera) * movementForce;
        forceDirection += move.ReadValue<Vector2>().y * GetCameraForward(playerCamera) * movementForce;

        AnimMoveTransition();
    }

    private void FixedUpdate() 
    {
        rb.AddForce(forceDirection, ForceMode.Impulse);
        forceDirection = Vector3.zero;

        //make the player fall faster
        if(rb.velocity.y < 0f)
        {
            rb.velocity -= Vector3.down * Physics.gravity.y * fallSpeed * Time.fixedDeltaTime;
        }

        //regulate max speed
        Vector3 horizontalVelocity = rb.velocity;
        horizontalVelocity.y = 0;
        if(horizontalVelocity.sqrMagnitude > maxSpeed * maxSpeed)
        {
            rb.velocity = horizontalVelocity.normalized * maxSpeed + Vector3.up * rb.velocity.y;
        }

        //disable run if the player is not moving
        if (rb.velocity.magnitude <= 0.5f)
        {
            isRunning = false;
            movementForce = defaultSpeed;
        }

        LookAt();
    }

    //make the player always look in the opposite direction of the camera
    private void LookAt()
    {
        Vector3 direction = rb.velocity;
        direction.y = 0f;

        if(move.ReadValue<Vector2>().sqrMagnitude > 0.1f && direction.sqrMagnitude > 0.1f)
        {
            this.rb.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }
        else
        {
            rb.angularVelocity = Vector3.zero;
        }
    }

    //move camera based on mouse or right stick inputs
    private Vector3 GetCameraRight(Camera playerCamera)
    {
        Vector3 right = playerCamera.transform.right;
        right.y = 0;
        return right.normalized;
    }
    private Vector3 GetCameraForward(Camera playerCamera)
    {
        Vector3 forward = playerCamera.transform.forward;
        forward.y = 0;
        return forward.normalized;
    }

    //jump if the player is on the ground
    private void Dojump(InputAction.CallbackContext obj)
    {
        if(IsGrounded())
        {
            forceDirection += Vector3.up * jumpForce;
            animator.SetTrigger("Jump");
        }
        Debug.Log(IsGrounded());
    }

    //run if the player press on a specified key
    private void Run(InputAction.CallbackContext context)
    {
        if (!isRunning)
        {
            isRunning = true;
            movementForce = runSpeed;
        }
        else
        {
            isRunning = false;
            movementForce = defaultSpeed;
        }
    }

    //check if the player is on the ground, the float value in the "if" method depends of the size of the object
    private bool IsGrounded()
    {
        Ray ray = new Ray(transform.GetChild(0).transform.position + Vector3.up * 0.25f, Vector3.down);
        if(Physics.Raycast(ray, out RaycastHit hit, groundCheckDistance))
        return true;
        else
        return false;
    }

    //change the blend and blend speed between the animations of : idle, walk and run
    private void AnimMoveTransition()
    {
        
        if (move.ReadValue<Vector2>() != Vector2.zero)
        {
            blendThreshold = Mathf.Lerp(blendThreshold, 0.5f, Time.deltaTime * blendSpeed);

            if (isRunning)
            {
                blendThreshold = Mathf.Lerp(blendThreshold, 1.25f, Time.deltaTime * blendSpeed);
            }
        }
        else
        {
            blendThreshold = Mathf.Lerp(blendThreshold, 0f, Time.deltaTime * blendSpeed);
        }
        //Debug.Log(blendThreshold);
        //Debug.Log(rb.velocity.magnitude);
        animator.SetFloat("Blend", blendThreshold);
        
    }
}

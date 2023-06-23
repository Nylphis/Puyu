using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class NewTPSController : MonoBehaviour
{
    [Header("Setup field")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float groundCheckSphereRadius = 0.1f;
    [SerializeField] private GameObject groundCheck;
    [Range(0,30)] public float mouseSensivityMultiplier = 10f;


    [Header("Movement values")]
    [SerializeField] [Range(0,20)] private float speed = 10f;
    [SerializeField] [Range(0,50)] private float runSpeed = 20f;
    [SerializeField] [Range(0,5)] private float jumpHeight = 3.5f;
    [SerializeField] [Range(-100,0)] private float gravity = -30f;
    [SerializeField] [Range(0,10)] private float runAcceleration = 2f;
    [SerializeField] [Range(0,100)] private float rotationSpeed = 10f;
    [SerializeField] private bool keepRunActive;

    [Header("Cinemachine Camera Reference")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Cinemachine.CinemachineFreeLook cinemachineFreelook;

    [Header("Animator reference")]
    public Animator animator;
    [Range(0f, 10f)] public float  blendSpeed = 1f;
    private float blendThreshold;

    [Header("Sound Reference")]
    public AudioSource walkSound;
    public AudioSource runSound;
    public AudioSource jumpSound;

    private bool playWalk;
    private bool playRun;
    private Vector2 horizontalInput;
    private Vector3 horizontalVelocity;
    private Vector3 verticalVelocity = Vector3.zero;
    private bool isGrounded;
    private bool isJumping;
    private bool isRunning;
    private float defaultSpeed;
    private float timeSinceLastMove;
    private float timeThreshold = 0.2f;
    private float baseSensivityX;
    private float baseSensivityY;

    private void Awake() 
    {
        //Cursor.lockState = CursorLockMode.Locked;
        defaultSpeed = speed;
        baseSensivityX = cinemachineFreelook.m_XAxis.m_MaxSpeed;
        baseSensivityY = cinemachineFreelook.m_YAxis.m_MaxSpeed;
    }

    private void Update() 
    {
        AnimMoveTransition();
        MouseSensivity();
    }
    private void FixedUpdate()
    {
        isGrounded = Physics.CheckSphere(groundCheck.transform.position, groundCheckSphereRadius, groundMask);

        if(isGrounded)
        {
            verticalVelocity.y = 0;
        }
        if (!isGrounded)
        {
            stopWalkSound();
            stopRunSound();
        }

        horizontalVelocity = (GetCameraRight(playerCamera) * horizontalInput.x + GetCameraForward(playerCamera) * horizontalInput.y) * speed;
        controller.Move(horizontalVelocity * Time.deltaTime);

        if (isJumping)
        {
            if(isGrounded)
            {
                verticalVelocity.y = Mathf.Sqrt(-2f * jumpHeight * gravity);
                playJumpSound();
            }
            isJumping = false;
        }

        verticalVelocity.y += gravity * Time.deltaTime;
        controller.Move(verticalVelocity * Time.deltaTime);

        LookAt();

        if(!keepRunActive) // make the player stop running when he stop moving (can be disable in the inspector)
        {     
            if (horizontalVelocity.magnitude > 0.01f) // Check if the player move
            {
                timeSinceLastMove = Time.time; //Update the time since the last player move
            }

            if (Time.time - timeSinceLastMove > timeThreshold && horizontalVelocity.magnitude <= 0.01f)
            {
                isRunning = false;
            }
        }

        if (!isRunning)
        {
            speed = Mathf.Lerp(speed, defaultSpeed, Time.deltaTime * runAcceleration);
            playWalkSound();
            stopRunSound();
        }
        else
        {
            speed = Mathf.Lerp(speed, runSpeed, Time.deltaTime * runAcceleration);
            playRunSound();
            stopWalkSound();
        }
    }

//get the move value send by the playerInputManager
    public void ReceiveInput (Vector2 _horizontalInput)
    {
        horizontalInput = _horizontalInput;
    }

//activate jump (movement and animation)
    public void OnJumpPressed()
    {
        animator.SetTrigger("Jump");
        isJumping = true;
    }

//switch if run is true or false
    public void OnRunPressed ()
    {
        if (!isRunning)
        {
            isRunning = true;
        }
        else
        {
            isRunning = false;
        }
    }

//get the forward and right vector of the assigned camera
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

//make the player look in the opposite direction of the camera when going forward
    private void LookAt()
    {
        /*
        float direction = horizontalInput.magnitude;

        if(direction != 0f)
        {
            transform.rotation = Quaternion.LookRotation(GetCameraForward(playerCamera), Vector3.up);
        }
        else
        {
            transform.rotation = Quaternion.LookRotation(controller.Move(), Vector3.up);
        }
        */

        Vector3 direction = horizontalVelocity;
        direction.y = 0f;

        if(horizontalVelocity.sqrMagnitude > 0.1f && direction.sqrMagnitude > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction, Vector3.up), rotationSpeed *Time.deltaTime);
        }
    }

//draw the ground check sphere
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.transform.position, groundCheckSphereRadius);
    }

//change the blend and blend speed between the animations of : idle, walk and run
    private void AnimMoveTransition()
    {
        
        if (horizontalInput.magnitude != 0f)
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
            stopWalkSound();
            stopRunSound();
        }

        animator.SetFloat("Blend", blendThreshold);
        
    }

//update the mouse sensivity of the cinemachine freelook camera
    public void MouseSensivity()
    {
        cinemachineFreelook.m_XAxis.m_MaxSpeed = (baseSensivityX * mouseSensivityMultiplier / 10);
        cinemachineFreelook.m_YAxis.m_MaxSpeed = (baseSensivityY * mouseSensivityMultiplier / 10);
        //print(cinemachineFreelook.m_XAxis.m_MaxSpeed);
        //print(cinemachineFreelook.m_YAxis.m_MaxSpeed);
    }
    public void playWalkSound()
    {
        if(playWalk == true)
        {
            walkSound.Play();
            print("play walk");
            playWalk = false;
        }
    }
    public void playRunSound()
    {
        if (playRun == true)
        {
            runSound.Play();
            print("play run");
            playRun = false;
        }
    }
    public void playJumpSound()
    {
        jumpSound.Play();
        print("play jump");
    }
    
    public void stopWalkSound()
    {
        walkSound.Stop();
        print("stop walk");
        playWalk = true;
    }
    public void stopRunSound()
    {
        runSound.Stop();
        print("stop run");
        playRun = true;
    }
    public void stopJumpSound()
    {
        jumpSound.Stop();
        print("stop jump");
    }
}

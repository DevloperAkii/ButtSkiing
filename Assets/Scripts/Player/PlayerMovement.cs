using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour{

    [Header("Movement Settings")]
    [SerializeField]
    private float speed = 100.0f;
    [SerializeField]
    private float jumpForce = 50.0f;
    [SerializeField]
    private float gravity = -15.0f;

    [SerializeField]
    private float rotationSpeed = 10.0f;

    [Header("Ground Check Settings")]
    [SerializeField]
    private LayerMask groundLayer;
    [SerializeField]
    private float groundCheckSphereOffset = 0.2f;
    [SerializeField]
    private float groundCheckSphereRadius = 0.6f;

    [Header("Animation Settings")]
    [SerializeField]
    private float animtionSmoothTime = 4.0f;

    [Header("Slide Effects References")]
    [SerializeField]
    private ParticleSystem slideParticles;

    private Rigidbody m_RB;
    private Animator m_Animator;
    private Camera m_Cam;

    private Vector2 m_MoveInput;
    private Vector3 m_TargetPosition;

    private bool canJump;
    private bool m_IsGrounded;

    //Used For Animation Only
    private float m_VelocityX;
    private float m_VelocityY;

    private void Start(){

        m_RB = GetComponent<Rigidbody>();
        m_Animator = GetComponentInChildren<Animator>();
        m_Cam = Camera.main;
    }
    private void Update(){
        m_MoveInput = Vector2.zero;
        m_MoveInput.x += Keyboard.current.dKey.value;
        m_MoveInput.x -= Keyboard.current.aKey.value;
        m_MoveInput.y += Keyboard.current.wKey.value;
        m_MoveInput.y -= Keyboard.current.sKey.value;

        canJump = Keyboard.current.spaceKey.wasPressedThisFrame;

        CheckForGround();

        m_VelocityX = Mathf.Lerp(m_VelocityX, m_MoveInput.x, animtionSmoothTime * Time.deltaTime);
        m_VelocityY = Mathf.Lerp(m_VelocityY, m_MoveInput.y, animtionSmoothTime * Time.deltaTime);

        m_Animator.SetFloat("VelocityX", m_VelocityX);
        m_Animator.SetFloat("VelocityY", m_VelocityY);

        // Calculate the target direction based on the camera's forward vector, ignoring the y component
        Vector3 targetDir = m_Cam.transform.forward;
        targetDir.y = 0;
        targetDir = targetDir.normalized;

        //then rotate the player according to the desire target direction
        if (targetDir != Vector3.zero){
            Quaternion lookRot = Quaternion.LookRotation(targetDir , Vector3.up);
            Quaternion smootedRotation = Quaternion.Slerp(transform.rotation, lookRot, rotationSpeed * Time.deltaTime);
            transform.rotation = smootedRotation;
        }

        const float trashold = 2.0f; //Temp Maybe Change
        if (m_IsGrounded && m_RB.linearVelocity.magnitude > trashold)
        {
            slideParticles.Play();
        }
    }

    private void FixedUpdate()
    {
        m_TargetPosition = (m_Cam.transform.forward * m_MoveInput.y + m_Cam.transform.right * m_MoveInput.x) + transform.position;
        m_TargetPosition.y = m_RB.position.y;

        Vector3 moveDir = m_TargetPosition - m_RB.position;
        moveDir *= speed * Time.deltaTime;

        m_RB.AddForce(moveDir, ForceMode.Force);

        if (m_IsGrounded)
        {
            if (canJump){
                m_RB.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
                canJump = false;
            }
        }
        else
        {
            if(m_RB.linearVelocity.y > -60.0f){
                m_RB.AddForce(Vector3.up * gravity * Time.fixedDeltaTime, ForceMode.Impulse);
            }
            else{
                m_RB.linearVelocity = new Vector3(m_RB.linearVelocity.x, -40.0f, m_RB.linearVelocity.z);
            }
        }
    }

    private void OnDrawGizmos(){
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position + (Vector3.down * groundCheckSphereOffset), groundCheckSphereRadius);
    }

    private void CheckForGround(){
        m_IsGrounded = false;
        if(Physics.CheckSphere(transform.position + (Vector3.down * groundCheckSphereOffset), groundCheckSphereRadius, groundLayer))
        {
            m_IsGrounded = true;
        }
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DizovulMovement : MonoBehaviour
{
    private CharacterController controller;
    public float Speed;
    public float InputX;
    public float InputZ;
    private float animationSwitchingPont;
    private Vector3 moveDirection;
    private Vector3 velocity;
    private Vector3 move;
    private Animator animator;
    public Transform mainCameraTransform;
    private readonly float Gravity = -9.81f;
    private Vector3 seged;
    private int jumpHash;
    private float isFight1;
    private float isFight2;
    private int fight1Hash;
    private int fight2Hash;

    private int _life;
    public int LifeHandler {
        set
        {   if ((_life + value) > 8) _life = 8;
            else _life = value+_life;
            FindObjectOfType<Slider>().value = _life;
        } 
       
    }

    void Start() {
        
        controller = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        mainCameraTransform = GameObject.FindWithTag("MainCamera").transform;
        jumpHash = Animator.StringToHash("Jump");
        fight1Hash = Animator.StringToHash("isFight1");
        fight2Hash = Animator.StringToHash("isFight2");
        LifeHandler = 4;
    }


    void Update() {
        InputX = Input.GetAxis("Horizontal");
        InputZ = Input.GetAxis("Vertical");
        isFight1 = Input.GetAxis("Fire1");
        isFight2 = Input.GetAxis("Fire2");

        if (controller.isGrounded) {
            velocity.y = 0f;
            animator.SetBool(jumpHash, false);
            if (Input.GetButton("Jump")) Jump();


        }
        else UseGravity();

        if (isFight1 > 0 || isFight2 > 0) Attack(isFight1);

        if (Input.GetButton("Jump")) Jump();
        else
        {
            moveDirection = new Vector3(InputX, 0, InputZ);
            move = InputX * mainCameraTransform.right + InputZ * mainCameraTransform.forward;
            controller.Move(move * Speed * Time.deltaTime);
            SetAnimation(InputX, InputZ);
            InputX = 0;
            InputZ = 0;
        }
    }

    private void SetAnimation(float InputX, float InputZ) {
        animationSwitchingPont = new Vector2(InputX, InputZ).sqrMagnitude;
        animator.SetFloat("Speed", animationSwitchingPont, 0.0f, Time.deltaTime);
        transform.rotation = mainCameraTransform.rotation;
    }

    private void UseGravity() {
        velocity.x = 0f;
        velocity.z = 0f;
        velocity.y += Gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void Jump() {
        animator.SetBool(jumpHash, true);
        seged = new Vector3(transform.position.x, transform.position.y, (transform.position.z + InputZ * 0.01f));
        transform.position = seged;
        //A vigág koordinátája szerint dolgozik
    }

    private void Attack(float isFight1)
    {
        if (isFight1 > 0) animator.SetBool(fight1Hash, true);
        else animator.SetBool(fight2Hash, true);

    }



}
    
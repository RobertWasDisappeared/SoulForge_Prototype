using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour {
    public float moveSpeed = 5f;

    public Transform cameraTransform;

    private Vector2 moveInput;
    private CharacterController controller;

    private float verticalVelocity;

    public float gravity = -9.81f;

    public float jumpHeight = 2f;

    void Start() {
        controller = GetComponent<CharacterController>();
    }

    public void OnMove(InputValue value) {
        moveInput = value.Get<Vector2>();
    }

    void Update() {
        Vector3 cameraForward = cameraTransform.forward;
        cameraForward.y = 0;
        cameraForward.Normalize () ;

        Vector3 cameraRight = cameraTransform.right ;
        cameraRight.y = 0 ;
        cameraRight.Normalize() ;

        Vector3 direction =
            cameraForward * moveInput.y +
            cameraRight * moveInput.x;

        if ( direction.magnitude > 0 ) {
            direction = direction.normalized ;
        }

        if ( direction != Vector3.zero ) {
            transform.rotation = Quaternion.LookRotation ( direction ) ;
        }

        if (controller.isGrounded && verticalVelocity < 0) {
            verticalVelocity = -1f ;
        }

        if (controller.isGrounded && Keyboard.current.spaceKey.wasPressedThisFrame) {
            verticalVelocity = Mathf.Sqrt ( jumpHeight * -2f * gravity ) ;
        }


        verticalVelocity += gravity * Time.deltaTime ;


        Vector3 velocity = direction * moveSpeed ;

        velocity.y = verticalVelocity ;


        controller.Move ( velocity * Time.deltaTime ) ;
    }
}
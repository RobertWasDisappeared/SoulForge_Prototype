using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;

    private Vector2 moveInput;

    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    void Update()
    {
        Vector3 direction = new Vector3(
            moveInput.x,
            0,
            moveInput.y
        );

        direction = direction.normalized;

        transform.Translate(
            direction * moveSpeed * Time.deltaTime
        );
    }
}
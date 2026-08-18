using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    public float mouseSensitivity = 50f;

    float rotationX = 0f;
    float rotationY = 0f;

    void Update()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x;
        float mouseY = mouseDelta.y;

        rotationY += mouseX * mouseSensitivity * Time.deltaTime;

        rotationX -= mouseY * mouseSensitivity * Time.deltaTime;

        rotationX = Mathf.Clamp(rotationX, -60f, 70f);

        transform.rotation = Quaternion.Euler(rotationX, rotationY, 0);
    }
}
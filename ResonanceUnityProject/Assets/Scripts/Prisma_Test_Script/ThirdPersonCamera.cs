using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform player;
    public float camSensitivity = 200f;
    public float minY = -30;
    public float maxY = 60;
    float rotationX = 0f;
    public float distanceFromPlayer = 4f;
    public float heightFromPlayer = 4f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * camSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * camSensitivity * Time.deltaTime;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, minY, maxY);

        transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);

        player.Rotate(Vector3.up * mouseX);
    }
    void LateUpdate()
    {
        transform.position = player.position;
        Camera.main.transform.localPosition = new Vector3(0, heightFromPlayer, +distanceFromPlayer);
    }
}
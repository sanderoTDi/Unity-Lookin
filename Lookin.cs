using UnityEngine;

public class Lookin : MonoBehaviour
{
    [Header("Settings")]
    public float sensitivity = 2f;

    [SerializeField] private Transform x;
    [SerializeField] private Transform y;

    [SerializeField] private float minY = -90f;
    [SerializeField] private float maxY = 90f;
    [SerializeField] private bool lockCursor = true;

    public float MouseX { get; private set; }
    public float MouseY { get; private set; }

    public float Yaw { get; private set; }
    public float Pitch { get; private set; }

    void Awake()
    {
        if (lockCursor)
            Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (x)
        {
            MouseX = Input.GetAxisRaw("Mouse X");
            Yaw += MouseX * sensitivity;

            x.localRotation = Quaternion.Euler(x.localEulerAngles.x, Yaw, 0f);
        }
        if (y)
        {
            MouseY = Input.GetAxisRaw("Mouse Y");

            Pitch -= MouseY * sensitivity;

            Pitch = Mathf.Clamp(Pitch, minY, maxY);

            y.localRotation = Quaternion.Euler(Pitch, y.localEulerAngles.y, 0);
        }
    }

    public void Turn(float angle) => Yaw += angle;

    public void ResetRotation()
    {
        Yaw = 0f;
        Pitch = 0f;
    }
}

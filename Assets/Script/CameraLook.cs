using UnityEngine;

public class CameraLook : MonoBehaviour
{
    [Header("Sensitivity")]
    [SerializeField] private float sensitivityX = 2f;
    [SerializeField] private float sensitivityY = 2f;

    [Header("Clamp Vertical")]
    [SerializeField] private float minY = -80f;
    [SerializeField] private float maxY = 80f;

    [Header("References")]
    [SerializeField] private Transform playerBody;

    private float rotationX = 0f;

    // Touch
    private int lookFingerId = -1;
    private Vector2 lastLookPos;

    private void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        HandleMouseLook();
#else
        HandleTouchLook();
#endif
    }

    // ── MOUSE (Editor / PC) ───────────────────────────────
    private void HandleMouseLook()
    {
        float deltaX = Input.GetAxis("Mouse X") * sensitivityX * 50f * Time.deltaTime;
        float deltaY = Input.GetAxis("Mouse Y") * sensitivityY * 50f * Time.deltaTime;

        playerBody.Rotate(Vector3.up * deltaX);

        rotationX -= deltaY;
        rotationX = Mathf.Clamp(rotationX, minY, maxY);
        transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
    }

    // ── TOUCH (Mobile) ────────────────────────────────────
    private void HandleTouchLook()
    {
        foreach (Touch touch in Input.touches)
        {
            bool isRightSide = touch.position.x > Screen.width / 2f;

            if (touch.phase == TouchPhase.Began && isRightSide && lookFingerId == -1)
            {
                lookFingerId = touch.fingerId;
                lastLookPos = touch.position;
            }
            else if (touch.fingerId == lookFingerId)
            {
                if (touch.phase == TouchPhase.Moved)
                {
                    Vector2 delta = touch.position - lastLookPos;
                    lastLookPos = touch.position;

                    playerBody.Rotate(Vector3.up * delta.x * sensitivityX * Time.deltaTime);

                    rotationX -= delta.y * sensitivityY * Time.deltaTime;
                    rotationX = Mathf.Clamp(rotationX, minY, maxY);
                    transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    lookFingerId = -1;
                }
            }
        }
    }
}
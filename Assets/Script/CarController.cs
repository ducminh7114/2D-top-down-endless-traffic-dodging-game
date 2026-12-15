
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float followSpeed = 5f;
    public float minX = -6f;
    public float maxX = 6f;

    [Header("Drift")]
    public float maxDriftAngle = 47f;
    public float driftSpeed = 8f;

    [Header("Touch Controls")]
    public bool useTouchControls = true;

    private float targetX;
    private float originalZRotation;
    private float targetRotation;

    private bool isMoving;
    private int activeFingerId = -1;

    private void Start()
    {
        originalZRotation = transform.eulerAngles.z;
        targetX = transform.position.x;
    }

    private void Update()
    {
        HandleInput();
        MoveCar();
        RotateCar();
    }

    // ----------------------------------
    // TOUCH / MOUSE INPUT
    // ----------------------------------

    private void HandleInput()
    {
        float direction = 0f;

        if (useTouchControls && Input.touchCount > 0)
        {
            Touch touch = GetControlTouch();

            if (touch.fingerId != -1)
            {
                if (touch.phase == TouchPhase.Began ||
                    touch.phase == TouchPhase.Moved ||
                    touch.phase == TouchPhase.Stationary)
                {
                    direction = touch.position.x <
                        Screen.width * 0.5f ? -1f : 1f;
                }
                else
                {
                    activeFingerId = -1;
                }
            }
        }
        else if (Input.GetMouseButton(0))
        {
            // Mouse support for Unity Editor and BlueStacks.
            direction = Input.mousePosition.x <
                Screen.width * 0.5f ? -1f : 1f;
        }

        isMoving = direction != 0f;

        if (isMoving)
        {
            targetX += direction * followSpeed * Time.deltaTime;
            targetX = Mathf.Clamp(targetX, minX, maxX);

            targetRotation = direction * -maxDriftAngle;
        }
        else
        {
            targetRotation = 0f;
        }
    }

    private Touch GetControlTouch()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);

            if (activeFingerId == -1)
            {
                if (touch.phase == TouchPhase.Began)
                {
                    activeFingerId = touch.fingerId;
                    return touch;
                }
            }
            else if (touch.fingerId == activeFingerId)
            {
                return touch;
            }
        }

        return new Touch { fingerId = -1 };
    }

    // ----------------------------------
    // CAR MOVEMENT
    // ----------------------------------

    private void MoveCar()
    {
        Vector3 position = transform.position;

        position.x = Mathf.Lerp(
            position.x,
            targetX,
            followSpeed * Time.deltaTime
        );

        transform.position = position;
    }

    // ----------------------------------
    // CAR DRIFT ROTATION
    // ----------------------------------

    private void RotateCar()
    {
        float currentRotation = Mathf.LerpAngle(
            transform.eulerAngles.z,
            originalZRotation + targetRotation,
            driftSpeed * Time.deltaTime
        );

        transform.rotation = Quaternion.Euler(
            transform.eulerAngles.x,
            transform.eulerAngles.y,
            currentRotation
        );
    }
}



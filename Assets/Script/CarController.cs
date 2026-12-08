
using UnityEngine;
using UnityEngine.UIElements;

public class playerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float followSpeed = 5f;
    public float minX = -6f;
    public float maxX = 6f;

    [Header("Drift")]
    public float maxDriftAngle = 47f;
    public float driftSpeed = 8f;

    [Header("UI Slider")]
    public UIDocument uiDocument;
    public string sliderName = "CarMovementSlider";

    private Slider movementSlider;

    private float targetX;
    private float originalZRotation;
    private float targetRotation;

    private void Start()
    {
        originalZRotation = transform.eulerAngles.z;

        if (uiDocument == null)
        {
            Debug.LogError("PlayerMovement: UIDocument is not assigned!");
            return;
        }

        movementSlider = uiDocument.rootVisualElement.Q<Slider>(sliderName);

        if (movementSlider == null)
        {
            Debug.LogError("PlayerMovement: Cannot find slider named " + sliderName);
            return;
        }

        movementSlider.lowValue = minX;
        movementSlider.highValue = maxX;

        targetX = transform.position.x;
        movementSlider.value = targetX;

        movementSlider.RegisterValueChangedCallback(OnSliderChanged);
    }

    private void OnSliderChanged(ChangeEvent<float> evt)
    {
        targetX = evt.newValue;

        float direction = Mathf.Sign(targetX - transform.position.x);

        if (Mathf.Abs(targetX - transform.position.x) > 0.05f)
        {
            // Left = negative angle, Right = positive angle
            targetRotation = -direction * maxDriftAngle;
        }
    }

    private void Update()
    {
        Vector3 position = transform.position;

        position.x = Mathf.Lerp(
            position.x,
            targetX,
            followSpeed * Time.deltaTime
        );

        transform.position = position;

        // Return to original rotation when the car reaches its target
        if (Mathf.Abs(targetX - transform.position.x) < 0.05f)
        {
            targetRotation = 0f;
        }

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

    private void OnDestroy()
    {
        if (movementSlider != null)
            movementSlider.UnregisterValueChangedCallback(OnSliderChanged);
    }
}


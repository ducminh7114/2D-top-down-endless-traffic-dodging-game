
using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public enum TrafficTurnDirection
{
    None,
    Left,
    Right,
    Random
}

public class TrafficVehicle : MonoBehaviour
{
    [Header("Lane Occupancy")]
    [Range(1, 2)]
    public int lanesOccupied = 1;

    [Header("Vehicle Size")]
    [Min(0.5f)]
    public float vehicleLength = 4f;

    [Header("Turning")]
    public TrafficTurnDirection turnDirection =
        TrafficTurnDirection.None;

    [Min(0f)]
    public float laneChangeDelay = 1f;

    [Min(0.1f)]
    public float laneChangeDuration = 1f;

    [Header("Rotation")]
    public float turnAngle = 45f;
    public float rotationSpeed = 5f;

    [Header("Turn Signal Lights (URP 2D)")]
    public Light2D RightHeadlight;
    public Light2D LeftHeadlight;

    [Min(0.05f)]
    public float blinkInterval = 0.3f;

    [Header("Golden Vehicle")]
    [Range(0f, 1f)]
    public float goldenChance = 0.01f;

    // Allows this vehicle to become golden.
    public bool canBecomeGolden = false;

    // Identifies an actual golden vehicle.
    public bool isGolden = false;

    public TrafficVehicle goldenPrefab;

    [Header("Golden Coin")]
    public GameObject goldCoin;

    [Header("Coin Collection Effect")]
    public GameObject coinCollectPrefab;
    public float CollectPrefabDuration = 0.4f;

    [Header("Coin Reward")]
    public int CoinReward = 1;

    [Header("Coin Collection Audio")]
    public AudioClip coinCollectSound;

    [Range(0f, 1f)]
    public float coinSoundVolume = 1f;

    private bool coinCollected = false;
    private bool initialized;

    private float moveSpeed;
    private float despawnY;

    private float startingX;
    private float targetX;

    private float elapsed;
    private float turnElapsed;

    private bool canTurn;
    private float targetRotation;

    private Coroutine blinkCoroutine;
    private bool turningLightStarted;

    [HideInInspector] public bool carriesPowerUp;

    public void Initialize(
        float speed,
        float destinationX,
        bool shouldTurn,
        float destroyY)
    {
        moveSpeed = speed;
        targetX = destinationX;
        despawnY = destroyY;

        startingX = transform.position.x;
        canTurn = shouldTurn;

        elapsed = 0f;
        turnElapsed = 0f;

        turningLightStarted = false;
        coinCollected = false;
        initialized = true;

        if (targetX > startingX)
            targetRotation = -turnAngle;
        else if (targetX < startingX)
            targetRotation = turnAngle;
        else
            targetRotation = 0f;

        GenerateGoldenVehicle();

        if (LeftHeadlight != null)
            LeftHeadlight.enabled = false;

        if (RightHeadlight != null)
            RightHeadlight.enabled = false;

        // Show coin only on golden vehicles
        if (goldCoin != null)
        {
            goldCoin.SetActive(isGolden);
        }
    }


    private void GenerateGoldenVehicle()
    {
        // Only vehicles allowed to become golden can roll.
        if (!canBecomeGolden || isGolden)
            return;

        if (goldenPrefab == null)
            return;

        // Random percentage check.
        if (Random.value >= goldenChance)
            return;

        TrafficVehicle goldenVehicle = Instantiate(
            goldenPrefab,
            transform.position,
            transform.rotation,
            transform.parent
        );

        // Mark as an actual golden vehicle.
        goldenVehicle.isGolden = true;

        goldenVehicle.Initialize(
            moveSpeed,
            targetX,
            canTurn,
            despawnY
        );

        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isGolden || coinCollected)
            return;

        if (!other.CompareTag("Player"))
            return;

        // Prevent multiple collections.
        coinCollected = true;

        // Spawn coin collection effect.
        if (coinCollectPrefab != null)
        {
            GameObject effect = Instantiate(
                coinCollectPrefab,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, CollectPrefabDuration);
        }

        // Add coins to player.
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddCoins(CoinReward);
        }

        // Play collection sound.
        if (coinCollectSound != null)
        {
            AudioSource.PlayClipAtPoint(
                coinCollectSound,
                transform.position,
                coinSoundVolume
            );
        }

        Debug.Log(
            "Golden Vehicle Collected! +" +
            CoinReward + " coin(s)"
        );

        // Destroy golden vehicle.
        Destroy(gameObject);
    }
    private void StartTurningLight()
    {
        Light2D selectedLight = null;

        switch (turnDirection)
        {
            case TrafficTurnDirection.Left:
                selectedLight = LeftHeadlight;
                break;

            case TrafficTurnDirection.Right:
                selectedLight = RightHeadlight;
                break;

            case TrafficTurnDirection.Random:
                selectedLight = Random.value > 0.5f
                    ? LeftHeadlight
                    : RightHeadlight;
                break;
        }

        if (selectedLight != null)
        {
            if (blinkCoroutine != null)
                StopCoroutine(blinkCoroutine);

            blinkCoroutine = StartCoroutine(
                BlinkLight(selectedLight)
            );
        }
    }

    // --------------------------------
    // VEHICLE MOVEMENT
    // --------------------------------

    private void Update()
    {
        if (!initialized)
            return;

        float deltaTime = GetTrafficDeltaTime();

        elapsed += deltaTime;

        Vector3 position = transform.position;

        // Move vehicle downward.
        position.y -= moveSpeed * deltaTime;

        if (canTurn && elapsed >= laneChangeDelay)
        {
            turnElapsed += deltaTime;

            if (!turningLightStarted)
            {
                turningLightStarted = true;
                StartTurningLight();
            }

            float t = Mathf.Clamp01(
                turnElapsed / laneChangeDuration
            );

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            position.x = Mathf.Lerp(
                startingX,
                targetX,
                smoothT
            );

            float direction = Mathf.Sign(
                targetX - startingX
            );

            float targetAngle =
                -turnAngle * direction * (1f - smoothT);

            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                Quaternion.Euler(0f, 0f, targetAngle),
                rotationSpeed * deltaTime
            );
        }

        transform.position = position;

        if (transform.position.y <= despawnY)
        {
            Destroy(gameObject);
        }
    }

    private IEnumerator BlinkLight(Light2D targetLight)
    {
        if (targetLight == null)
            yield break;

        float timer = 0f;
        float blinkTimer = 0f;

        bool lightOn = false;

        float interval = Mathf.Max(0.05f, blinkInterval);

        while (timer < laneChangeDuration)
        {
            float deltaTime = GetTrafficDeltaTime();

            timer += deltaTime;
            blinkTimer += deltaTime;

            while (blinkTimer >= interval)
            {
                blinkTimer -= interval;

                lightOn = !lightOn;
                targetLight.enabled = lightOn;
            }

            yield return null;
        }

        targetLight.enabled = false;
        blinkCoroutine = null;
    }

    private void OnDestroy()
    {
        if (blinkCoroutine != null)
            StopCoroutine(blinkCoroutine);
    }

    private float GetTrafficDeltaTime()
    {
        float scale = PowerUpManager.Instance != null
            ? PowerUpManager.Instance.TrafficTimeScale
            : 1f;

        return Time.deltaTime * scale;
    }
}

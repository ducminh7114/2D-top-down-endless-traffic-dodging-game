using UnityEngine;

/// <summary>
/// Random fog events for a portrait 2D (orthographic) game.
/// Everything is drawn in the game world with SpriteRenderers (no UI Document):
///  - one or two full-view fog image layers that drift slowly
///  - a top cover that hides 10-30% of the screen height with a soft lower edge
/// Fog begins once the score reaches startScore, then repeats at random intervals.
/// GameManager drives it through CheckScore(), ResetFog().
/// </summary>
public class FogManager : MonoBehaviour
{
    private enum FogState
    {
        Disabled,
        Waiting,
        FadingIn,
        Active,
        FadingOut
    }

    [Header("Enable")]
    [Tooltip("Turn the whole fog system on or off. Can be toggled while playing.")]
    public bool enableFog = true;

    [Header("Trigger")]
    [Tooltip("Fog starts appearing once the score reaches this value.")]
    public int startScore = 500;

    [Tooltip("Random wait (seconds) before the FIRST fog after startScore is reached.")]
    public float firstFogDelayMin = 3f;
    public float firstFogDelayMax = 10f;

    [Tooltip("Random wait (seconds) between one fog ending and the next starting.")]
    public float delayBetweenFogMin = 15f;
    public float delayBetweenFogMax = 40f;

    [Header("Fog Duration (seconds)")]
    [Tooltip("Random time the fog stays fully visible.")]
    public float fogDurationMin = 8f;
    public float fogDurationMax = 20f;

    public float fadeInTime = 2f;
    public float fadeOutTime = 3f;

    [Header("Fog Image")]
    [Tooltip("Soft, semi-transparent fog / cloud image (PNG with alpha).")]
    public Sprite fogSprite;
    public Color fogColor = new Color(0.85f, 0.88f, 0.92f, 1f);

    [Range(0f, 1f)]
    public float fogMaxAlpha = 0.6f;

    [Tooltip("Adds a second image layer moving the opposite way (more depth, more overdraw).")]
    public bool useSecondLayer = true;

    [Tooltip("Drift speed of the fog image.")]
    public float driftSpeed = 0.25f;

    [Tooltip("Drift distance as a fraction of the screen width.")]
    [Range(0f, 0.3f)]
    public float driftAmount = 0.12f;

    [Header("Top Cover")]
    [Tooltip("Hides part of the top of the screen while fog is active.")]
    public bool useTopCover = true;

    [Tooltip("Optional. Needs to be opaque at the top and fade to transparent at the bottom. " +
             "If empty a soft gradient is generated automatically.")]
    public Sprite coverSprite;

    [Range(0f, 1f)] public float minCoverPercent = 0.10f;
    [Range(0f, 1f)] public float maxCoverPercent = 0.30f;

    [Range(0f, 1f)]
    public float coverMaxAlpha = 0.95f;

    [Header("Rendering")]
    [Tooltip("Leave empty to use Camera.main.")]
    public Camera targetCamera;

    [Tooltip("Optional. Use a Sprite-Unlit-Default material so night lighting does not darken the fog.")]
    public Material fogMaterial;

    public string sortingLayerName = "Default";

    [Tooltip("Must be higher than traffic, player and power-ups.")]
    public int sortingOrder = 50;

    public float fogWorldZ = 0f;

    // ---------------- Public read-only info ----------------

    public bool IsFogActive => fogAmount > 0.01f;
    public float FogAmount01 => fogAmount;
    public float CurrentCoverPercent => useTopCover ? targetCover * fogAmount : 0f;

    // ---------------- Private state ----------------

    private const float LayerOverscan = 1.3f;

    private FogState state = FogState.Disabled;
    private float stateTimer;
    private float activeDuration;

    private float fogAmount;
    private float targetCover;

    private bool scoreReached;
    private float driftTime;
    private float layerPhaseA;
    private float layerPhaseB;

    private SpriteRenderer layerA;
    private SpriteRenderer layerB;
    private SpriteRenderer cover;

    private Texture2D generatedCoverTexture;
    private Sprite generatedCoverSprite;

    // ====================================================
    // UNITY
    // ====================================================

    private void OnValidate()
    {
        firstFogDelayMax = Mathf.Max(firstFogDelayMin, firstFogDelayMax);
        delayBetweenFogMax = Mathf.Max(delayBetweenFogMin, delayBetweenFogMax);
        fogDurationMax = Mathf.Max(fogDurationMin, fogDurationMax);
        maxCoverPercent = Mathf.Max(minCoverPercent, maxCoverPercent);
    }

    private void Awake()
    {
        BuildRenderers();
    }

    private void OnDestroy()
    {
        if (layerA != null) Destroy(layerA.gameObject);
        if (layerB != null) Destroy(layerB.gameObject);
        if (cover != null) Destroy(cover.gameObject);

        if (generatedCoverSprite != null) Destroy(generatedCoverSprite);
        if (generatedCoverTexture != null) Destroy(generatedCoverTexture);
    }

    private void Update()
    {
        // Disabled by checkbox, or score not reached yet.
        if (!enableFog || !scoreReached)
        {
            if (state != FogState.Disabled || fogAmount > 0f)
                HideFog();

            return;
        }

        if (state == FogState.Disabled)
            EnterWaiting(true);

        float dt = Time.deltaTime; // stops while paused (timeScale = 0)

        driftTime += dt;

        switch (state)
        {
            case FogState.Waiting:
                stateTimer -= dt;

                if (stateTimer <= 0f)
                    BeginFog();
                break;

            case FogState.FadingIn:
                stateTimer += dt;

                fogAmount = fadeInTime <= 0f
                    ? 1f
                    : Mathf.SmoothStep(0f, 1f, stateTimer / fadeInTime);

                if (stateTimer >= fadeInTime)
                {
                    fogAmount = 1f;
                    state = FogState.Active;
                    stateTimer = activeDuration;
                }
                break;

            case FogState.Active:
                stateTimer -= dt;

                if (stateTimer <= 0f)
                {
                    state = FogState.FadingOut;
                    stateTimer = 0f;
                }
                break;

            case FogState.FadingOut:
                stateTimer += dt;

                fogAmount = fadeOutTime <= 0f
                    ? 0f
                    : 1f - Mathf.SmoothStep(0f, 1f, stateTimer / fadeOutTime);

                if (stateTimer >= fadeOutTime)
                {
                    fogAmount = 0f;
                    EnterWaiting(false);
                }
                break;
        }
    }

    private void LateUpdate()
    {
        ApplyVisuals();
    }

    // ====================================================
    // PUBLIC API (called by GameManager)
    // ====================================================

    /// <summary>Call whenever the score changes.</summary>
    public void CheckScore(int score)
    {
        if (score >= startScore)
            scoreReached = true;
    }

    /// <summary>Hides the fog immediately and waits for the score again (new run / game over).</summary>
    public void ResetFog()
    {
        scoreReached = false;
        HideFog();
    }

    /// <summary>Starts a fog right now. Useful for testing.</summary>
    [ContextMenu("Test Fog Now")]
    public void TriggerFogNow()
    {
        if (!Application.isPlaying || !enableFog)
            return;

        scoreReached = true;
        BeginFog();
    }

    public void SetFogEnabled(bool value)
    {
        enableFog = value;
    }

    // ====================================================
    // STATE HELPERS
    // ====================================================

    private void EnterWaiting(bool first)
    {
        state = FogState.Waiting;

        stateTimer = first
            ? Random.Range(firstFogDelayMin, firstFogDelayMax)
            : Random.Range(delayBetweenFogMin, delayBetweenFogMax);
    }

    private void BeginFog()
    {
        targetCover = Random.Range(minCoverPercent, maxCoverPercent);
        activeDuration = Random.Range(fogDurationMin, fogDurationMax);

        layerPhaseA = Random.Range(0f, Mathf.PI * 2f);
        layerPhaseB = Random.Range(0f, Mathf.PI * 2f);

        if (layerA != null) layerA.flipX = Random.value > 0.5f;
        if (layerB != null) layerB.flipX = Random.value > 0.5f;

        state = FogState.FadingIn;
        stateTimer = 0f;
    }

    private void HideFog()
    {
        state = FogState.Disabled;
        stateTimer = 0f;
        fogAmount = 0f;

        SetRenderersEnabled(false, false, false);
    }

    // ====================================================
    // RENDERING
    // ====================================================

    private void BuildRenderers()
    {
        layerA = CreateRenderer("FogLayerA", sortingOrder);
        layerB = CreateRenderer("FogLayerB", sortingOrder + 1);
        cover = CreateRenderer("FogTopCover", sortingOrder + 2);

        layerA.sprite = fogSprite;
        layerB.sprite = fogSprite;

        cover.sprite = coverSprite != null
            ? coverSprite
            : GetGeneratedCoverSprite();

        if (fogSprite == null)
            Debug.LogWarning("FogManager: Fog Sprite is not assigned. Only the top cover will be shown.");
    }

    private SpriteRenderer CreateRenderer(string objectName, int order)
    {
        GameObject go = new GameObject(objectName);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sortingLayerName = sortingLayerName;
        sr.sortingOrder = order;

        if (fogMaterial != null)
            sr.sharedMaterial = fogMaterial;

        sr.enabled = false;

        return sr;
    }

    private Sprite GetGeneratedCoverSprite()
    {
        if (generatedCoverSprite != null)
            return generatedCoverSprite;

        const int width = 4;
        const int height = 64;
        const float solidFraction = 0.3f; // top 30% of the cover is fully opaque

        generatedCoverTexture = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        generatedCoverTexture.wrapMode = TextureWrapMode.Clamp;
        generatedCoverTexture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < height; y++)
        {
            float v = y / (float)(height - 1); // 0 = bottom, 1 = top

            float alpha = Mathf.SmoothStep(
                0f,
                1f,
                Mathf.Clamp01(v / (1f - solidFraction))
            );

            for (int x = 0; x < width; x++)
                generatedCoverTexture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
        }

        generatedCoverTexture.Apply(false, true);

        generatedCoverSprite = Sprite.Create(
            generatedCoverTexture,
            new Rect(0f, 0f, width, height),
            new Vector2(0.5f, 0.5f),
            100f
        );

        return generatedCoverSprite;
    }

    private void SetRenderersEnabled(bool a, bool b, bool c)
    {
        if (layerA != null) layerA.enabled = a;
        if (layerB != null) layerB.enabled = b;
        if (cover != null) cover.enabled = c;
    }

    private void ApplyVisuals()
    {
        if (fogAmount <= 0.001f)
        {
            SetRenderersEnabled(false, false, false);
            return;
        }

        if (targetCamera == null)
            targetCamera = Camera.main;

        if (targetCamera == null || !targetCamera.orthographic)
        {
            SetRenderersEnabled(false, false, false);
            return;
        }

        float viewHeight = targetCamera.orthographicSize * 2f;
        float viewWidth = viewHeight * targetCamera.aspect;

        Vector3 camPos = targetCamera.transform.position;

        // ---------- Fog image layers ----------

        bool showA = fogSprite != null;
        bool showB = fogSprite != null && useSecondLayer;

        if (showA)
        {
            PlaceLayer(
                layerA,
                camPos,
                viewWidth,
                viewHeight,
                1f,
                layerPhaseA,
                1f
            );
        }

        if (showB)
        {
            PlaceLayer(
                layerB,
                camPos,
                viewWidth,
                viewHeight,
                0.7f,
                layerPhaseB,
                -0.8f
            );
        }

        // ---------- Top cover ----------

        float coverHeight = viewHeight * targetCover * fogAmount;
        bool showCover = useTopCover && cover.sprite != null && coverHeight > 0.01f;

        if (showCover)
        {
            Vector2 size = cover.sprite.bounds.size;

            cover.transform.localScale = new Vector3(
                viewWidth / size.x * 1.5f,
                coverHeight / size.y,
                1f
            );

            cover.transform.position = new Vector3(
                camPos.x,
                camPos.y + viewHeight * 0.5f - coverHeight * 0.27f,
                fogWorldZ
            );

            Color c = fogColor;
            c.a = coverMaxAlpha * fogAmount;
            cover.color = c;
        }

        SetRenderersEnabled(showA, showB, showCover);
    }

    private void PlaceLayer(
        SpriteRenderer layer,
        Vector3 camPos,
        float viewWidth,
        float viewHeight,
        float alphaFactor,
        float phase,
        float speedFactor)
    {
        Vector2 size = layer.sprite.bounds.size;

        // Uniform "cover" fit with some overscan so drifting never shows an edge.
        float scale = Mathf.Max(viewWidth / size.x, viewHeight / size.y) * LayerOverscan;

        layer.transform.localScale = new Vector3(scale, scale, 1f);

        float t = driftTime * driftSpeed * speedFactor + phase;

        layer.transform.position = new Vector3(
            camPos.x + Mathf.Sin(t) * viewWidth * driftAmount,
            camPos.y + Mathf.Cos(t * 0.6f) * viewHeight * driftAmount * 0.3f,
            fogWorldZ
        );

        Color c = fogColor;
        c.a = fogMaxAlpha * fogAmount * alphaFactor;
        layer.color = c;
    }
}
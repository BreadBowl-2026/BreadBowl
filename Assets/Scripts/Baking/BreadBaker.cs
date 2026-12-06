
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;
using BreadBowl;
using BreadBowl.Dough;
using BreadBowl.Bowling;

public class BreadBaker : MonoBehaviour
{
    [Header("Baking Times")]
    [SerializeField] private float bakeTime = 8f;
    [SerializeField] private float perfectEndTime = 11f;
    [SerializeField] private float maxBakeTime = 15f;

    [SerializeField] private float bakingSpeed = 1.5f;

    [Header("Knead")]
    [SerializeField] private AnimationCurve riseByKnead = new AnimationCurve(
        new Keyframe(0f, 0f), new Keyframe(1f, 1f), new Keyframe(2f, 1f),
        new Keyframe(3f, 0.3f));
    [SerializeField] private AnimationCurve lumpByKnead = new AnimationCurve(
        new Keyframe(0f, 1f), new Keyframe(1f, 0f), new Keyframe(2f, 0f),
        new Keyframe(3f, 0.4f));
    // [SerializeField] private float minRiseFraction = 0.5f;
    [SerializeField] private float maxLumpiness = 0.15f;
    [Range(0f, 3f)]
    [SerializeField] private float fallbackKneadPosition = 1.5f;
    [SerializeField, Range(0f, 0.5f)] private float riseSpread = 0.15f;

    [SerializeField] private Vector3 rawSize = new Vector3(3f, 0.8f, 3f);
    [SerializeField] private Vector3 bakedSize = new Vector3(3.3f, 2.5f, 3.3f);

    [Header("Baked Bread Texture")]
    [SerializeField] private float maxNormalStrength = 2f;
    [SerializeField] private float startFriction = .8f;
    [SerializeField] private float endFriction = 0.2f;

    [Header("Spin")]
    [SerializeField] private float underbakedAngularDamping = 1.5f;
    [SerializeField] private float bakedAngularDamping = 0.05f;

    [Header("UI")]
    [SerializeField] private Slider bakingProgress;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text statusText;

    [SerializeField] private Button startButton;
    [SerializeField] private Button takeOutButton;

    [SerializeField] private OvenDoor ovenDoor;
    public event System.Action Started;
    public event System.Action Finished;

    [Header("Audio")]
    [SerializeField] private AudioClip ovenTickingSound;
    [SerializeField] private AudioClip ovenDingSound;

    public Mesh BakedMesh => doughMesh;
    public Material BakedMaterial => doughMaterial;

    private Transform dough;
    private Material doughMaterial;
    private float dynamicFriction;
    private float staticFriction;
    private float angularDamping;
    private Mesh doughMesh;
    private Vector3[] originalVertices;
    private Vector3 startPosition;
    private Bounds originalBounds;
    private KneadResult kneadResult;
    private float[] vertexRise;
    private float[] vertexLump;
    private BreadShape shape;

    // private float kneadRise = 1f;
    private float kneadWidth = 1f;
    private const int SpreadRings = 2;
    private const int SpreadSamples = 8;

    private bool isBaking = false;
    private float elapsedTime = 0f;
    private Coroutine bakingCoroutine;

    void Start()
    {
        
        dough = transform;
        doughMaterial = GetComponent<Renderer>().material;
        ResetCrust();

        MeshFilter filter = GetComponent<MeshFilter>();

        if (filter.sharedMesh == null)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            filter.sharedMesh = sphere.GetComponent<MeshFilter>().sharedMesh;
            Destroy(sphere);
        }

        UseMesh(filter.sharedMesh);

        if (shape != null)
        {
            ApplyShape();
        }

        dough.localScale = rawSize;
        startPosition = dough.localPosition;

        bakingProgress.value = 0f;

        doughMaterial.color = new Color(0.93f, 0.85f, 0.65f);

        startButton.onClick.AddListener(StartBaking);
        takeOutButton.onClick.AddListener(TakeOutBread);

        takeOutButton.gameObject.SetActive(false);

        UpdateTimer();

        if (statusText != null)
            statusText.text = "Ready to Bake";
    }

    public void SetKneadResult(KneadResult result)
    {
        kneadResult = result;
    }

    public void SetShape(BreadShape newShape)
    {
        shape = newShape;

        if (doughMesh != null)
        {
            ApplyShape();
            dough.localScale = rawSize;
        }
    }

    private void ApplyShape()
    {
        rawSize = shape.RawSize;
        bakedSize = shape.BakedSize;
        UseMesh(shape.Mesh);
    }

    private void UseMesh(Mesh source)
    {
        if (doughMesh != null)
        {
            Destroy(doughMesh);
        }

        doughMesh = Instantiate(source);
        GetComponent<MeshFilter>().mesh = doughMesh;
        originalVertices = doughMesh.vertices;
        originalBounds = doughMesh.bounds;
    }
    
    private void ResetCrust()
    {
        doughMaterial.SetFloat("_BumpScale", 0f);
        dynamicFriction = startFriction;
        staticFriction = startFriction;
        angularDamping = underbakedAngularDamping;
    }

    public void StartBaking()
    {
        if (isBaking) return;

        CacheKneadValues();

        if (ovenDoor == null)
            ovenDoor = FindFirstObjectByType<OvenDoor>();

        if (ovenDoor != null)
            ovenDoor.CloseDoor();

        elapsedTime = 0f;

        UpdateTimer();

        if (statusText != null)
            statusText.text = "Baking...";

        dough.localScale = rawSize;
        dough.localPosition = startPosition;
        doughMaterial.color = new Color(0.93f, 0.85f, 0.65f);

        ChangeShape(0f);

        bakingProgress.value = 0f;

        isBaking = true;

        startButton.gameObject.SetActive(false);
        takeOutButton.gameObject.SetActive(true);

        AudioManager.Instance?.PlayContinuousSound(ovenTickingSound);

        bakingCoroutine = StartCoroutine(Bake());
        Started?.Invoke();
    }

    public void ResetBake()
    {
        if (doughMesh == null)
        {
            return;
        }

        isBaking = false;
        bakingCoroutine = null;
        kneadResult = null;
        elapsedTime = 0f;

        dough.localScale = rawSize;
        doughMaterial.color = new Color(0.93f, 0.85f, 0.65f);
        ResetCrust();
        doughMesh.vertices = originalVertices;
        doughMesh.RecalculateNormals();
        doughMesh.RecalculateBounds();

        bakingProgress.value = 0f;
        startButton.gameObject.SetActive(true);
        takeOutButton.gameObject.SetActive(false);
        UpdateTimer();

        if (statusText != null)
        {
            statusText.text = "Ready to Bake";
        }
    }

    IEnumerator Bake()
    {

        Color rawColor = new Color(0.93f, 0.85f, 0.65f);
        Color bakedColor = new Color(0.78f, 0.55f, 0.28f);
        Color burntColor = new Color(0.35f, 0.18f, 0.08f);

        ResetCrust();

        while (elapsedTime < maxBakeTime)
        {
            elapsedTime += Time.deltaTime * bakingSpeed;

            elapsedTime = Mathf.Min(elapsedTime, maxBakeTime);
            UpdateTimer();

            float progress = Mathf.Clamp01(elapsedTime / bakeTime);

            Vector3 finalSize = new Vector3(
                bakedSize.x * kneadWidth,
                bakedSize.y,
                bakedSize.z * kneadWidth
            );

            dough.localScale = Vector3.Lerp(
                rawSize,
                finalSize,
                progress
            );

            float rise = dough.localScale.y - rawSize.y;
            dough.localPosition = startPosition + Vector3.up * rise / 2f;


            float browning = Mathf.Clamp01((progress - 0.3f) / 0.7f);
            doughMaterial.color = Color.Lerp(rawColor, bakedColor, browning);

            if (elapsedTime > perfectEndTime)
            {
                float overbake = Mathf.InverseLerp(
                    perfectEndTime, maxBakeTime, elapsedTime
                );

                doughMaterial.color = Color.Lerp(
                    bakedColor, burntColor, overbake
                );
            }

            // increase normal map texture
            float t = Mathf.Clamp01(elapsedTime / perfectEndTime);
            float normalStrength = Mathf.Pow(t, 2f) * maxNormalStrength;
            doughMaterial.SetFloat("_BumpScale", normalStrength);

            float friction = Mathf.Lerp(startFriction, endFriction, t * t);
            dynamicFriction = friction;
            staticFriction = friction;

            angularDamping = Mathf.Lerp(underbakedAngularDamping, bakedAngularDamping, progress);

            ChangeShape(progress);

            bakingProgress.value = Mathf.Clamp01(
                elapsedTime / maxBakeTime
            );

            yield return null;
        }

        elapsedTime = maxBakeTime;
        FinishBaking(true);
    }

    public void TakeOutBread()
    {
        if (!isBaking) return;

        if (bakingCoroutine != null)
        {
            StopCoroutine(bakingCoroutine);
            bakingCoroutine = null;
        }

        FinishBaking(false);
    }

    void FinishBaking(bool burnt)
    {
        isBaking = false;
        bakingCoroutine = null;

        AudioManager.Instance?.StopContinuousSound();
        PlayOvenDingSound();

        if (ovenDoor == null)
            ovenDoor = FindFirstObjectByType<OvenDoor>();

        if (ovenDoor != null)
            ovenDoor.OpenDoor();

        takeOutButton.gameObject.SetActive(false);
        startButton.gameObject.SetActive(true);

        UpdateTimer();

        if (statusText != null)
        {
            if (burnt)
                statusText.text = "Burnt!";
            else if (elapsedTime < bakeTime)
                statusText.text = "Underbaked!";
            else if (elapsedTime <= perfectEndTime)
                statusText.text = "Perfect Bake!";
            else
                statusText.text = "Overbaked!";
        }

        Finished?.Invoke();
    }

    void PlayOvenDingSound()
    {
        if (ovenDingSound == null)
        {
            Debug.Log("No button sound assigned.");
            return;
        }

        if (AudioManager.Instance == null)
        {
            Debug.Log("AudioManager instance not found.");
            return;
        }

        AudioManager.Instance.PlaySFX(ovenDingSound);
    }

    void ChangeShape(float progress)
    {
        Vector3[] vertices = new Vector3[originalVertices.Length];

        float bottom = originalBounds.min.y;
        float top = originalBounds.max.y;
        float scaleY = Mathf.Lerp(rawSize.y, bakedSize.y, progress);

        for (int i = 0; i < vertices.Length; i++)
        {
            Vector3 vertex = originalVertices[i];

            float targetHeight = Mathf.Lerp(rawSize.y, bakedSize.y, vertexRise[i]);
            float localRise = Mathf.Lerp(rawSize.y, targetHeight, progress) / scaleY;

            vertex.y = bottom + (vertex.y - bottom) * localRise;

            float height = Mathf.InverseLerp(bottom, top, originalVertices[i].y);
            float topInfluence = Mathf.SmoothStep(0f, 1f, height);

            float noise = Mathf.PerlinNoise(
                vertex.x * 7f + 1.3f,
                vertex.z * 7f + 2.7f
            ) - 0.5f;

            float lumpiness = vertexLump[i] * maxLumpiness * progress * topInfluence;

            vertex.x += noise * lumpiness;
            vertex.y += noise * lumpiness * 0.6f;
            vertex.z += noise * lumpiness;

            vertices[i] = vertex;
        }

        doughMesh.vertices = vertices;
        doughMesh.RecalculateNormals();
        doughMesh.RecalculateBounds();
    }

    void CacheKneadValues()
    {
        int count = originalVertices.Length;
        vertexRise = new float[count];
        vertexLump = new float[count];

        float total = 0f;

        for (int i = 0; i < count; i++)
        {
            Vector2 uv = VertexUV(originalVertices[i]);
            vertexRise[i] = SpreadRise(uv);
            vertexLump[i] = Mathf.Clamp01(lumpByKnead.Evaluate(KneadPositionAt(uv)));
            total += vertexRise[i];
        }

        kneadWidth = Mathf.Lerp(0.94f, 1f, total / count);
    }

    Vector2 VertexUV(Vector3 vertex)
    {
        return new Vector2(
            Mathf.InverseLerp(originalBounds.min.x, originalBounds.max.x, vertex.x),
            Mathf.InverseLerp(originalBounds.min.z, originalBounds.max.z, vertex.z)
        );
    }

    float KneadPositionAt(Vector2 uv)
    {
        if (kneadResult == null)
        {
            return fallbackKneadPosition;
        }

        return kneadResult.Settings.KneadPosition(kneadResult.Sample(uv));
    }

    float RiseAt(Vector2 uv)
    {
        return Mathf.Clamp01(riseByKnead.Evaluate(KneadPositionAt(uv)));
    }

    float SpreadRise(Vector2 uv)
    {
        Vector2 center = new Vector2(0.5f, 0.5f);
        float total = RiseAt(uv);
        float weightTotal = 1f;

        for (int ring = 1; ring <= SpreadRings; ring++)
        {
            float radius = riseSpread * ring / SpreadRings;
            float weight = 1f - (float)ring / (SpreadRings + 1);

            for (int s = 0; s < SpreadSamples; s++)
            {
                float angle = s * Mathf.PI * 2f / SpreadSamples;
                Vector2 sample = uv + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

                if ((sample - center).sqrMagnitude > 0.25f)
                {
                    continue;
                }

                total += RiseAt(sample) * weight;
                weightTotal += weight;
            }
        }

        return total / weightTotal;
    }

    void UpdateTimer()
    {
        if (timerText == null) return;

        int seconds = Mathf.FloorToInt(elapsedTime);

        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        timerText.text = $"{minutes:00}:{remainingSeconds:00}";
    }

    public LoafStats CreateStats()
    {
        float progress = Mathf.Clamp01(elapsedTime / bakeTime);

        return new LoafStats
        {
            DynamicFriction = dynamicFriction,
            StaticFriction = staticFriction,
            AngularDamping = angularDamping,
            Rise = Average(vertexRise) * progress,
            Lumpiness = Average(vertexLump) * progress,
            Stickiness = Stickiness()
        };
    }

    private float Stickiness()
    {
        float grip = Mathf.InverseLerp(endFriction, startFriction, dynamicFriction);
        float drag = Mathf.InverseLerp(bakedAngularDamping, underbakedAngularDamping, angularDamping);
        return (grip + drag) / 2f;
    }

    private static float Average(float[] values)
    {
        float total = 0f;

        foreach (float value in values)
        {
            total += value;
        }

        return values.Length > 0 ? total / values.Length : 0f;
    }
}



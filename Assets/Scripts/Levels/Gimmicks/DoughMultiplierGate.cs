using System.Collections.Generic;
using BreadBowl.Bowling;
using BreadBowl.Levels;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class DoughMultiplierGate : LevelGoal
{
    [Header("Multiply")]
    [Tooltip("How many bonus loaves this gate adds each time a loaf goes through it")]
    [SerializeField, Min(1)] private int bonusLoafCount = 2;
    [Tooltip("Bonus loaves from other gates can be multiplied here too. A gate never multiplies its own bonus loaves")]
    [SerializeField] private bool canCloneClones = false;

    [Header("Solid frame")]
    [Tooltip("Adds solid collider posts on both sides of the opening. The opening itself stays a trigger, so bonus dough only spawns when the loaf passes through it.")]
    [SerializeField] private bool solidPosts = true;
    [SerializeField, Min(0.01f)] private float postWidth = 0.12f;

    [Header("Bonus dough placement")]
   
    [SerializeField, Min(0.1f)] private float spawnAhead = 0.65f;
    [SerializeField, Min(0.05f)] private float sideSpacing = 0.36f;
    [SerializeField, Min(0f)] private float outwardSpeed = 0.3f;

    private readonly List<Loaf> bonusLoaves = new List<Loaf>();
    // Loaves already multiplied by this gate this roll, including the ones it spawned
    private readonly HashSet<Loaf> multipliedLoaves = new HashSet<Loaf>();
    private Loaf rolledLoaf;
    private float spawnHeight;

    // True once a loaf has passed through the gate this roll and spawned bonus dough.
    public bool BonusReleased { get; private set; }

    private void Awake()
    {
        BoxCollider opening = GetComponent<BoxCollider>();
        opening.isTrigger = true;
        if (solidPosts)
            BuildPosts(opening);
    }

    // Solid posts sit just outside each side of the trigger opening (local X axis).
    private void BuildPosts(BoxCollider opening)
    {
        if (transform.Find("GatePost Left") != null)
            return;

        float offset = opening.size.x * 0.5f + postWidth * 0.5f;
        for (int i = 0; i < 2; i++)
        {
            GameObject post = new GameObject(i == 0 ? "GatePost Left" : "GatePost Right");
            post.transform.SetParent(transform, false);
            post.layer = gameObject.layer;

            BoxCollider box = post.AddComponent<BoxCollider>();
            box.isTrigger = false;
            box.size = new Vector3(postWidth, opening.size.y, opening.size.z);
            box.center = opening.center + Vector3.right * (i == 0 ? -offset : offset);
        }
    }

    public override void OnRollStarted(Loaf loaf) => ResetBonus(loaf);
    public override void ResetForNextRoll() => ResetBonus(null);
    public override bool IsComplete(Loaf loaf) => true;
    private void OnTriggerEnter(Collider other) => TryMultiply(other);
    private void OnTriggerStay(Collider other) => TryMultiply(other);
    private void TryMultiply(Collider other)
    {
        // Only while a roll is going
        if (rolledLoaf == null)
            return;

        Loaf loaf = other.GetComponentInParent<Loaf>();
        if (loaf == null)
            return;

        // During a roll, any loaf other than the bowled one is a bonus loaf
        if (loaf != rolledLoaf && !canCloneClones)
            return;

        if (!multipliedLoaves.Add(loaf))
            return;

        Rigidbody originalBody = loaf.Body;
        if (originalBody == null)
            return;

        BonusReleased = true;
        spawnHeight = originalBody.position.y;

        Vector3 velocity = originalBody.linearVelocity;
        Vector3 forward = Vector3.ProjectOnPlane(velocity, Vector3.up);
        if (forward.sqrMagnitude < 0.0001f)
            forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up);

        forward.Normalize();
        Vector3 right = Vector3.Cross(Vector3.up, forward);
        Vector3 spawnCenter = loaf.transform.position + forward * spawnAhead;

        for (int i = 0; i < bonusLoafCount; i++)
        {
            // Spread evenly across, centred on the loaf: 2 copies sit at -1 and +1
            float offset = (i - (bonusLoafCount - 1) * 0.5f) * 2f;
            Vector3 side = right * offset;
            Vector3 spawnPosition = spawnCenter + side * sideSpacing;
            Loaf copy = Instantiate(loaf, spawnPosition, loaf.transform.rotation);
            copy.gameObject.name = $"Bonus Dough {bonusLoaves.Count + 1}";

            // Mark it before it can touch the trigger, so this gate never re-clones its own copies
            multipliedLoaves.Add(copy);

            Rigidbody body = copy.Body;
            if (body == null)
            {
                Debug.LogError("[Bonus Gate] Bonus dough has no Rigidbody.", copy);
                Destroy(copy.gameObject);
                continue;
            }

            bonusLoaves.Add(copy);
            body.isKinematic = false;
            body.detectCollisions = true;
            body.linearVelocity = velocity + side * outwardSpeed;
            body.angularVelocity = originalBody.angularVelocity;
            body.WakeUp();
        }
    }

    public bool HasMovingBonusDough(float speedThreshold)
    {
        float speedSquared = speedThreshold * speedThreshold;
        foreach (Loaf loaf in bonusLoaves)
        {
            if (loaf == null)
                continue;

            Rigidbody body = loaf.Body;
            if (body == null || body.position.y < spawnHeight - 3f)
                continue;

            if (body.linearVelocity.sqrMagnitude >= speedSquared)
                return true;
        }

        return false;
    }

    private void ResetBonus(Loaf nextLoaf)
    {
        foreach (Loaf loaf in bonusLoaves)
        {
            if (loaf != null)
                Destroy(loaf.gameObject);
        }

        bonusLoaves.Clear();
        multipliedLoaves.Clear();
        BonusReleased = false;
        rolledLoaf = nextLoaf;
    }
}
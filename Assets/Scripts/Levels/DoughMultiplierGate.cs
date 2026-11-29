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

    [Header("Bonus dough placement")]

    [SerializeField, Min(0.1f)] private float spawnAhead = 0.65f;
    [SerializeField, Min(0.05f)] private float sideSpacing = 0.36f;
    [SerializeField, Min(0f)] private float outwardSpeed = 0.3f;

    private readonly List<Loaf> bonusLoaves = new List<Loaf>();
    // Loaves already multiplied by this gate this roll, including the ones it spawned
    private readonly HashSet<Loaf> multipliedLoaves = new HashSet<Loaf>();
    private Loaf rolledLoaf;
    private float spawnHeight;

    private void Awake() => GetComponent<BoxCollider>().isTrigger = true;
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
        rolledLoaf = nextLoaf;
    }
}

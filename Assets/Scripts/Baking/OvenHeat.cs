using UnityEngine;
using UnityEngine.InputSystem;

namespace BreadBowl
{
    /// <summary>
    /// The heat minigame that drives a bake. A target heat (the bread icon)
    /// follows <see cref="targetCurve"/> with a little wobble; the player
    /// raises the oven heat by holding the left mouse button or Space and
    /// lets it fall by releasing. <see cref="Doneness"/> is the heat put in
    /// divided by the heat the target curve puts in, so following the icon
    /// gives 1, no heat gives 0, and full heat the whole time is well over 1.
    /// Heat within <see cref="Tolerance"/> of the target counts as on target.
    /// </summary>
    public class OvenHeat : MonoBehaviour
    {
        [Header("Run")]
        [SerializeField, Min(1f)] private float duration = 10f;

        [Header("Target")]
        [Tooltip("Target heat (0-1) over normalized time (0-1).")]
        [SerializeField] private AnimationCurve targetCurve =
            new AnimationCurve(
                new Keyframe(0f, 0f, 0f, 1.2f),
                new Keyframe(0.7f, 0.75f, 0f, 0f),
                new Keyframe(1f, 0.1f, -1.5f, 0f));
        [SerializeField, Range(0f, 0.3f)] private float wobbleAmount = 0.06f;
        [SerializeField, Min(0f)] private float wobbleSpeed = 0.8f;
        [SerializeField, Min(10)] private int curveSamples = 100;

        [Header("Heat")]
        [Tooltip("Heat gained per second while holding.")]
        [SerializeField, Min(0.01f)] private float riseRate = 0.5f;
        [Tooltip("Heat lost per second while released.")]
        [SerializeField, Min(0.01f)] private float fallRate = 0.4f;

        [Header("Scoring")]
        [Tooltip("How close to the target counts as on target.")]
        [SerializeField, Range(0.01f, 0.5f)] private float tolerance = 0.1f;

        public float Heat { get; private set; }
        public float Target { get; private set; }
        public bool IsRunning { get; private set; }
        public float Tolerance => tolerance;
        public float Duration => duration;
        public float TimeLeft => Mathf.Max(0f, duration - elapsed);
        public bool OnTarget => Mathf.Abs(Heat - Target) <= tolerance;

        /// <summary>Heat put in relative to following the target exactly.</summary>
        public float Doneness =>
            expectedDose > 0f ? heatDose / expectedDose : 0f;

        /// <summary>Share of the run (0-1) spent within tolerance.</summary>
        public float OnTargetShare => onTargetTime / duration;

        private float elapsed;
        private float heatDose;
        private float expectedDose;
        private float onTargetTime;
        private float wobbleSeed;
        private bool waitForRelease;

        public void Begin()
        {
            ResetRun();
            wobbleSeed = Random.Range(0f, 100f);
            expectedDose = TargetArea() * duration;
            Target = TargetAt(0f);

            // The click on Start Baking is still held; don't count it.
            waitForRelease = true;
            IsRunning = true;
        }

        /// <summary>Ends the run early, keeping its results.</summary>
        public void Stop()
        {
            IsRunning = false;
        }

        /// <summary>Clears the run back to idle.</summary>
        public void ResetRun()
        {
            IsRunning = false;
            elapsed = 0f;
            heatDose = 0f;
            onTargetTime = 0f;
            Heat = 0f;
            Target = 0f;
        }

        private void Update()
        {
            if (!IsRunning)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            bool held = IsHeld();

            if (waitForRelease)
            {
                waitForRelease = held;
                held = false;
            }

            elapsed = Mathf.Min(elapsed + deltaTime, duration);

            float rate = held ? riseRate : -fallRate;
            Heat = Mathf.Clamp01(Heat + rate * deltaTime);
            Target = TargetAt(elapsed);

            // Heat inside the zone counts as exactly on target, so staying
            // in the zone the whole run always bakes to 1.
            if (OnTarget)
            {
                heatDose += Target * deltaTime;
                onTargetTime += deltaTime;
            }
            else
            {
                heatDose += Heat * deltaTime;
            }

            if (elapsed >= duration)
            {
                IsRunning = false;
            }
        }

        private float TargetAt(float seconds)
        {
            float wobble = (Mathf.PerlinNoise(
                wobbleSeed, seconds * wobbleSpeed) - 0.5f) * 2f;
            return Mathf.Clamp01(targetCurve.Evaluate(seconds / duration) +
                wobble * wobbleAmount);
        }

        // Average target over the run, wobble included, so following the
        // icon exactly always gives a doneness of 1.
        private float TargetArea()
        {
            float total = 0f;

            for (int i = 0; i < curveSamples; i++)
            {
                float seconds = (i + 0.5f) / curveSamples * duration;
                total += TargetAt(seconds);
            }

            return total / curveSamples;
        }

        private static bool IsHeld()
        {
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;

            return (mouse != null && mouse.leftButton.isPressed) ||
                (keyboard != null && keyboard.spaceKey.isPressed);
        }
    }
}

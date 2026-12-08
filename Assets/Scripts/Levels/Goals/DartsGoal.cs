using System.Collections.Generic;
using BreadBowl.Bowling;
using UnityEngine;

namespace BreadBowl.Levels
{
    public class DartsGoal : LevelGoal, IResultReporter
    {
        [SerializeField] private float MaxScore = 100f;
        [SerializeField] private Transform targetCenter;
        [SerializeField][Min(0.01f), Tooltip("Outer scoring radius in world units.")]
        private float targetRadius = 3f;

        private Loaf hitLoaf;

        public float Score { get; private set; }

        [SerializeField] private ScoreSound[] scoreSounds;

        [System.Serializable]
        public struct ScoreSound
        {
            public float minScore;
            public AudioClip clip;
        }

        private void PlayScoreSound()
        {
            if (AudioManager.Instance == null || scoreSounds == null)
            {
                return;
            }

            foreach (ScoreSound tier in scoreSounds)
            {
                if (Score >= tier.minScore)
                {
                    AudioManager.Instance.PlaySFX(tier.clip);
                    return;
                }
            }
        }

        private void PlayMinimumScoreSound()
        {
            if (AudioManager.Instance == null
                || scoreSounds == null
                || scoreSounds.Length == 0)
            {
                return;
            }

            ScoreSound lowestTier = scoreSounds[0];
            foreach (ScoreSound tier in scoreSounds)
            {
                if (tier.minScore < lowestTier.minScore)
                {
                    lowestTier = tier;
                }
            }

            AudioManager.Instance.PlaySFX(lowestTier.clip);
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (hitLoaf != null)
            {
                return;
            }

            Loaf loaf = collision.collider.GetComponentInParent<Loaf>();
            if (loaf == null)
            {
                return;
            }

            Rigidbody body = loaf.Body;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;

            Transform scoringTransform = targetCenter != null ? targetCenter : transform;
            Vector3 localLoafCenter = scoringTransform.InverseTransformPoint(
                body.worldCenterOfMass);
            Vector3 worldPlanarOffset = scoringTransform.TransformVector(
                new Vector3(localLoafCenter.x, localLoafCenter.y, 0f));
            float distance = worldPlanarOffset.magnitude;
            int maxScore = Mathf.RoundToInt(MaxScore);
            float bandPosition = Mathf.Clamp01(1f - distance / targetRadius)
                * (maxScore + 1f);
            Score = Mathf.Clamp(Mathf.FloorToInt(bandPosition), 0, maxScore);
            hitLoaf = loaf;
            PlayScoreSound();

            Debug.Log(
                $"Darts score: {Score:0} (band position: {bandPosition:0.00})",
                this);
        }

        public override bool IsComplete(Loaf loaf)
        {
            return hitLoaf == loaf;
        }

        public override void OnRollStarted(Loaf loaf)
        {
            hitLoaf = null;
            Score = 0f;
        }

        public override void ResetForNextRoll()
        {
            if (hitLoaf == null)
            {
                PlayMinimumScoreSound();
            }

            hitLoaf = null;
            Score = 0f;
        }

        public void AddResults(List<ResultStat> stats)
        {
            stats.Add(new ResultStat("Score", Score.ToString("0")));
        }
    }
}
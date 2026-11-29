using System.Collections.Generic;
using BreadBowl.Bowling;
using UnityEngine;

namespace BreadBowl.Levels
{
    /// <summary>
    /// Every pin under the child PinSpawners has to be knocked down, over as
    /// many rolls as it takes. A pin that is down at the end of a roll stays
    /// down: the reset between rolls only stands up pins that are still
    /// standing. Fallen pins keep their physics and lie where they fell.
    /// </summary>
    public class PlunkoGoal : LevelGoal, IResultReporter
    {
        [SerializeField] private float knockedAngle = 30f;
        [SerializeField] private float settleTime = 1f;

        private Rigidbody[] pins;
        private Pose[] pinStarts;
        private Vector3[] pinUps;
        private int[] pinSets;
        private bool[] pinsDown;
        private int setCount;

        public override float SettleTime => settleTime;

        // PinSpawner spawns its pins in Awake, so they exist by Start.
        private void Start()
        {
            PinSpawner[] spawners = GetComponentsInChildren<PinSpawner>();
            List<Rigidbody> found = new List<Rigidbody>();
            List<int> sets = new List<int>();

            for (int s = 0; s < spawners.Length; s++)
            {
                foreach (Rigidbody pin in
                    spawners[s].GetComponentsInChildren<Rigidbody>())
                {
                    found.Add(pin);
                    sets.Add(s);
                }
            }

            setCount = spawners.Length;
            pins = found.ToArray();
            pinSets = sets.ToArray();
            pinStarts = new Pose[pins.Length];
            pinUps = new Vector3[pins.Length];
            pinsDown = new bool[pins.Length];

            for (int i = 0; i < pins.Length; i++)
            {
                Transform pin = pins[i].transform;
                pinStarts[i] = new Pose(pin.position, pin.rotation);
                pinUps[i] = Quaternion.Inverse(pin.rotation) * Vector3.up;
                pins[i].Sleep();
            }

            if (pins.Length == 0)
            {
                Debug.LogWarning("PlunkoGoal: no pins found under its "
                    + "PinSpawner children", this);
            }
        }

        public override bool IsComplete(Loaf loaf)
        {
            RecordFallenPins();

            int down = CountDown();
            Debug.Log($"{down} of {pins.Length} pins down, "
                + $"{CountSetsCleared()} of {setCount} sets cleared", this);

            return pins.Length > 0 && down == pins.Length;
        }

        public override void ResetForNextRoll()
        {
            // Record first: IsComplete is skipped when a constraint fails.
            RecordFallenPins();

            for (int i = 0; i < pins.Length; i++)
            {
                if (pinsDown[i])
                {
                    continue;
                }

                pins[i].linearVelocity = Vector3.zero;
                pins[i].angularVelocity = Vector3.zero;
                pins[i].transform.SetPositionAndRotation(
                    pinStarts[i].position, pinStarts[i].rotation);
                pins[i].Sleep();
            }
        }

        public void AddResults(List<ResultStat> stats)
        {
            stats.Add(new ResultStat("Sets cleared",
                $"{CountSetsCleared()} / {setCount}"));
        }

        private void RecordFallenPins()
        {
            for (int i = 0; i < pins.Length; i++)
            {
                if (!pinsDown[i] && !IsStanding(i))
                {
                    pinsDown[i] = true;
                }
            }
        }

        private int CountDown()
        {
            int down = 0;

            foreach (bool isDown in pinsDown)
            {
                if (isDown)
                {
                    down++;
                }
            }

            return down;
        }

        private int CountSetsCleared()
        {
            int cleared = 0;

            for (int s = 0; s < setCount; s++)
            {
                if (IsSetCleared(s))
                {
                    cleared++;
                }
            }

            return cleared;
        }

        private bool IsSetCleared(int set)
        {
            for (int i = 0; i < pins.Length; i++)
            {
                if (pinSets[i] == set && !pinsDown[i])
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsStanding(int index)
        {
            Vector3 up = pins[index].rotation * pinUps[index];
            return Vector3.Angle(up, Vector3.up) < knockedAngle;
        }
    }
}

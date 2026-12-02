using System.Collections.Generic;
using BreadBowl.Bowling;
using Unity.Hierarchy;
using UnityEngine;

namespace BreadBowl.Levels
{

    public class CurlingTargetGoal : LevelGoal
    {
        [SerializeField] private Transform targetCenter;
        [SerializeField] private float distanceToTargetCenter = 3f;
        [SerializeField] private Loaf enemyLoaf;

        //public void AddResults(List<ResultStat> stats)
        //{
        //    throw new System.NotImplementedException();
        //}

        public override bool IsComplete(Loaf loaf)
        {
            //return LoafDistanceFromTarget(loaf);
            if (enemyLoaf)
            {
                if (IsLoafInHouse(loaf) && LoafDistanceFromTarget(loaf) < LoafDistanceFromTarget(enemyLoaf))
                {
                    return true;
                } else
                {
                    return false;
                }
            } else
            {
                return IsLoafInHouse(loaf);
            }
        }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
        
        }

        private float LoafDistanceFromTarget(Loaf loaf)
        {
           return Vector3.Distance(loaf.gameObject.transform.position, targetCenter.position);
        }

        private bool IsLoafInHouse(Loaf loaf)
        {
            return LoafDistanceFromTarget(loaf) <= distanceToTargetCenter;
        }
    }

}
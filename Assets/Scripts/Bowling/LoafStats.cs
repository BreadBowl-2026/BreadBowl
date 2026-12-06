using System;
using UnityEngine;

namespace BreadBowl.Bowling
{
    [Serializable]
    public struct LoafStats
    {
        public float DynamicFriction;
        public float StaticFriction;
        public float AngularDamping;
        [Range(0f, 1f)] public float Rise;
        [Range(0f, 1f)] public float Lumpiness;
        [Range(0f, 1f)] public float Stickiness;
    }
}
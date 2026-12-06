using UnityEngine;
using UnityEngine.EventSystems;
using BreadBowl.Dough;

namespace BreadBowl.Bowling
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(MeshFilter))]
    [RequireComponent(typeof(MeshRenderer))]
    [RequireComponent(typeof(MeshCollider))]
    public class Loaf : MonoBehaviour, IPointerClickHandler
    {
        private Mesh mesh;
        private Material material;
        private PhysicsMaterial physicsMaterial;

        [SerializeField] private float maxDepenetrationVelocity = 2f;
        [SerializeField] private float maxAngularVelocity = 200f;
        [SerializeField][Min(1)] private int maxRolls = 3;
        [SerializeField] private LoafStats stats;
        [SerializeField] private BreadShape shape;

        public Rigidbody Body { get; private set; }
        public KneadResult Knead { get; private set; }
        public LoafStats Stats => stats;
        public int MaxRolls => maxRolls;
        public int RollsLeft { get; private set; }
        public BreadShape Shape => shape;

        [Header("Collision Audio")]
        [SerializeField] private AudioClip collisionSound;
        [SerializeField] private float minImpactVelocity = 1f;
        [SerializeField] private float minSoundInterval = 0.2f;

        private float lastSoundTime;

        public float RestHeight => -GetComponent<MeshFilter>().sharedMesh.bounds.min.y * transform.localScale.y;

        public event System.Action<Loaf> Clicked;

        private void Awake()
        {
            Body = GetComponent<Rigidbody>();
            Body.maxDepenetrationVelocity = maxDepenetrationVelocity;
            Body.maxAngularVelocity = maxAngularVelocity;
            RollsLeft = maxRolls;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            Clicked?.Invoke(this);
        }

        public void Build(
            Mesh bakedMesh, 
            Material bakedMaterial, 
            Vector3 scale, 
            KneadResult knead, 
            LoafStats bakedStats,
            BreadShape bakedShape
        ){
            mesh = bakedMesh;
            material = bakedMaterial;
            Knead = knead;
            shape = bakedShape;

            GetComponent<MeshFilter>().sharedMesh = mesh;
            GetComponent<MeshCollider>().sharedMesh = mesh;
            
            GetComponent<MeshRenderer>().sharedMaterial = material;
            transform.localScale = scale;
            stats = bakedStats;

            physicsMaterial = GetComponent<MeshCollider>().material;
            physicsMaterial.dynamicFriction = stats.DynamicFriction;
            physicsMaterial.staticFriction = stats.StaticFriction;

            Body.angularDamping = stats.AngularDamping;
        }

        private void OnCollisionEnter(Collision collision)
        {
            float impactVelocity = collision.relativeVelocity.magnitude;

            // not fast enough to make a sound
            if (impactVelocity < minImpactVelocity)
                return;

            // not enough time has passed since the last sound
            if (Time.time < lastSoundTime + minSoundInterval)
                return;

            if (collisionSound == null)
                return;

            AudioManager.Instance?.PlaySFXWithRandomPitch(collisionSound);

            lastSoundTime = Time.time;
        }

        private void OnDestroy()
        {
            if (mesh != null)
            {
                Destroy(mesh);
            }

            if (material != null)
            {
                Destroy(material);
            }

            if (physicsMaterial != null)
            {
                Destroy(physicsMaterial);
            }
        }

        public void UseRoll()
        {
            RollsLeft = Mathf.Max(0, RollsLeft - 1);
        }

    #if UNITY_EDITOR
        [ContextMenu("Save As Test Loaf")]
        private void SaveAsTestLoaf()
        {
            string prefabPath = UnityEditor.AssetDatabase.GenerateUniqueAssetPath(
                $"Assets/Prefabs/Parts/Bread/TestLoaves/{TestLoafName()}.prefab");

            Mesh savedMesh = Instantiate(mesh);
            Material savedMaterial = new Material(material);
            UnityEditor.AssetDatabase.CreateAsset(savedMesh, System.IO.Path.ChangeExtension(prefabPath, ".asset"));
            UnityEditor.AssetDatabase.CreateAsset(savedMaterial, System.IO.Path.ChangeExtension(prefabPath, ".mat"));

            GameObject copy = Instantiate(gameObject);
            copy.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            copy.GetComponent<MeshFilter>().sharedMesh = savedMesh;
            copy.GetComponent<MeshCollider>().sharedMesh = savedMesh;
            copy.GetComponent<MeshRenderer>().sharedMaterial = savedMaterial;

            UnityEditor.PrefabUtility.SaveAsPrefabAsset(copy, prefabPath);
            Destroy(copy);
        }

        private string TestLoafName()
        {
            if (Knead == null)
            {
                return "TestLoaf";
            }

            return $"TestLoaf U{Mathf.RoundToInt(Knead.UnderFraction * 100f)}" +
                $" W{Mathf.RoundToInt(Knead.WellFraction * 100f)}" +
                $" O{Mathf.RoundToInt(Knead.OverFraction * 100f)}";
        }
    #endif
    }
}

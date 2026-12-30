using UnityEngine;

public class ZoneTriggerChefSpawn : MonoBehaviour
{
    [SerializeField] private GameObject chef;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger!");
        if (other.CompareTag("BowlingBall"))
        {
            chef.SetActive(true);
        }
    }
}

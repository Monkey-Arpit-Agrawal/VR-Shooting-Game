using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    public GameObject targetPrefab;
    public int targetCount = 8;
    public float radius = 5f;

    void Start()
    {
        for (int i = 0; i < targetCount; i++)
        {
            Vector3 pos = transform.position + Random.insideUnitSphere * radius;
            pos.y = Mathf.Abs(pos.y) + 1f;
            Instantiate(targetPrefab, pos, Quaternion.identity);
        }
    }
}
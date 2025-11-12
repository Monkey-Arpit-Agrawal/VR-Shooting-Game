using UnityEngine;

public class Target : MonoBehaviour
{
    void Update()
    {
        transform.Rotate(Vector3.up * 25f * Time.deltaTime);
    }
}

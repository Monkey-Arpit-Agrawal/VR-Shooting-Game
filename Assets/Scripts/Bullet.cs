using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifetime = 3f;

    void Start() => Destroy(gameObject, lifetime);

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Target"))
        {
            Destroy(col.gameObject);
            ScoreManager.AddScore(1);
        }
        Destroy(gameObject);
    }
}


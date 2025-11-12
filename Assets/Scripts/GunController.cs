using UnityEngine;

public class GunController : MonoBehaviour
{
    public Transform muzzle;
    public GameObject bulletPrefab;
    public float bulletSpeed = 25f;

    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
            Shoot();
    }

    public void Shoot()
    {
        if (bulletPrefab && muzzle)
        {
            GameObject bullet = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
            Rigidbody rb = bullet.GetComponent<Rigidbody>();
            rb.velocity = muzzle.forward * bulletSpeed;
        }
    }
}
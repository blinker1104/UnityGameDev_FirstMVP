// SimpleSpawner.cs
using UnityEngine;

public class SimpleSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint; // 비워두면 자기 자신

    void Awake()
    {
        if (!firePoint) firePoint = transform;
        Time.timeScale = 1f; // 혹시 0으로 멈춰있으면
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            var pos = firePoint.position;
            pos.z = 0f;
            Instantiate(bulletPrefab, pos, Quaternion.identity);
        }
    }
}

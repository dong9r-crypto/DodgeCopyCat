using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint; // 총알이 발사될 위치 (대포 주둥이)를 위한 변수
    public float spawnRatemin = 0.5f;
    public float spawnRatemax = 3f;

    private Transform target;
    private float spawnRate;
    private float timeAfterSpawn;

    void Start()
    {
        timeAfterSpawn = 0f;
        spawnRate = Random.Range(spawnRatemin, spawnRatemax);
        target = FindFirstObjectByType<PlayerControll>().transform;
    }

    void Update()
    {
        // 대포가 플레이어를 바라보도록 회전합니다.
        transform.LookAt(target);

        timeAfterSpawn += Time.deltaTime;

        if (timeAfterSpawn >= spawnRate)
        {
            timeAfterSpawn = 0f;

            // firePoint의 위치와 회전에 맞춰 총알을 생성합니다.
            GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

            // 생성된 총알의 Bullet 스크립트를 가져와서 방향을 설정하는 함수를 호출합니다.
            Bullet bulletScript = bullet.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.SetDirection(target);
            }

            spawnRate = Random.Range(spawnRatemin, spawnRatemax);
        }
    }
}
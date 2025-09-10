using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 200;
    private Rigidbody bulletRigidbody;
    private Vector3 initialDirection;

    void Awake()
    {
        bulletRigidbody = GetComponent<Rigidbody>();

        // 총알의 수명을 5초로 설정합니다.
        // 이 코드가 총알이 생성된 후 5초가 지나면 파괴되도록 만듭니다.
        Destroy(gameObject, 7f);
    }

    public void SetDirection(Transform target)
    {
        transform.LookAt(target);
        initialDirection = transform.forward;
        bulletRigidbody.linearVelocity = initialDirection * speed;
    }

    void OnTriggerEnter(Collider other)
    {
        // 총알이 'Player' 태그를 가진 오브젝트와 겹쳤는지 확인합니다.
        if (other.CompareTag("Player"))
        {
            PlayerControll playerController = other.GetComponent<PlayerControll>();
            if (playerController != null)
            {
                playerController.Die();
            }

            // 플레이어에게 닿았을 때 총알을 즉시 파괴합니다.
            Destroy(gameObject);
        }
    }
}
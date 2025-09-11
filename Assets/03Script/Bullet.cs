using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 20;
    private Rigidbody bulletRigidbody;
    private Vector3 initialDirection;

    void Awake()
    {
        bulletRigidbody = GetComponent<Rigidbody>();

        // 총알의 수명을 7초로 설정
        // 총알이 생성된 후 7초가 지나면 코드 파괴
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
        // 총알이 'Player' 태그를 가진 오브젝트와 겹쳤는지 확인
        if (other.CompareTag("Player"))
        {
            PlayerControll playerController = other.GetComponent<PlayerControll>();
            if (playerController != null)
            {
                playerController.Die();
            }

            // 플레이어에게 닿았을 때 총알을 즉시 파괴
            Destroy(gameObject);
        }
    }
}
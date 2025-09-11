using UnityEngine;

public class spear : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        GameObject target = collision.gameObject;

        // 총알이 'Player' 태그를 가진 오브젝트와 겹쳤는지 확인
        if (target.CompareTag("Player"))
        {
            PlayerControll playerController = target.GetComponent<PlayerControll>();
            if (playerController != null)
            {
                playerController.Die();
            }

            // 플레이어에게 닿았을 때 총알을 즉시 파괴
            //Destroy(gameObject);
        }
    }
}

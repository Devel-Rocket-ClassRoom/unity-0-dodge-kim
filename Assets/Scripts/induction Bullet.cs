using UnityEngine;

public class inductionBullet : MonoBehaviour
{
    public float speed = 4f;

    private Rigidbody rigidBody;

    private Transform target; // 플레이어 위치를 저장할 변수
    private void Start() // 유니티 이벤트 함수
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.linearVelocity = transform.forward * speed;

        GameObject go = GameObject.FindWithTag("Player");
        if (go != null)
        {
            target = go.transform;
        }

        Destroy(gameObject, 3f);
    }
    private void OnTriggerEnter(Collider other) // 유니티 이벤트 함수
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.Damage();
        }
    }

    private void Update()
    {

        transform.LookAt(target);
        rigidBody.linearVelocity = transform.forward * speed;

    }
}

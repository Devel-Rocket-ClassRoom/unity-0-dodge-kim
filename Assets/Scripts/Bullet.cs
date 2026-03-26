using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 8f;

    private Rigidbody rigidBody;

    private void Start() // 유니티 이벤트 함수
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.linearVelocity = transform.forward * speed;

        Destroy(gameObject, 3f);
    }
    private void OnTriggerEnter(Collider other) // 유니티 이벤트 함수
    {
        if(other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.Damage();

            
        }
    }
    private void Update()
    {
        rigidBody.linearVelocity = transform.forward * speed;
    }
}

using UnityEngine;
using UnityEngine.UIElements;

public class SpreadBullet: MonoBehaviour
{
    public float speed = 8f;

    private Rigidbody rigidBody;

    private float SpreadTime = 1;

    private float timeAfterSpawn;
    public GameObject bulletPrefab;
    private Transform target;
    private float spawnRate;

    private void Start() // 유니티 이벤트 함수
    {
        rigidBody = GetComponent<Rigidbody>();
        rigidBody.linearVelocity = transform.forward * speed;
        spawnRate = 0.5f;
     
    }
    private void OnTriggerEnter(Collider other) // 유니티 이벤트 함수
    {
        if(other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.Damage();
        }
    }

    public void Update()
    {
        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn > spawnRate)
        {
            timeAfterSpawn = 0f;
            Spread();
            Destroy(gameObject);
        }

        // 속도 변경 즉시 반영
        rigidBody.linearVelocity = transform.forward * speed;
    }
    private void Spread()
    {
        GameObject bulletGo = Instantiate(bulletPrefab,
                   transform.position, transform.rotation);
        bulletGo.transform.Rotate(0, 20, 0);
        GameObject bulletGo2 = Instantiate(bulletPrefab,
            transform.position, transform.rotation);
        bulletGo2.transform.Rotate(0, -20, 0);

    }
}
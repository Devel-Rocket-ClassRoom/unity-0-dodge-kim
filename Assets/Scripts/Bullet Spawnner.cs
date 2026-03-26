using UnityEngine;

public class BulletSponaer : MonoBehaviour
{

    public GameObject bulletPrefab;
    public GameObject SpreadPrefab;
    public GameObject InductionPrefab;

    private int randomBullet;


    public float spawnRateMin = 0.5f;
    public float spawnRateMax = 3f;

    private Transform target;

    private float spawnRate;
    private float timeAfterSpawn;

    private void Start()
    {
        GameObject go = GameObject.FindWithTag("Player");
        if (go != null)
        {
            target = go.transform;
        }

        spawnRate = Random.Range(spawnRateMin, spawnRateMax);
    }

    private void Update()
    {
        timeAfterSpawn += Time.deltaTime;
        if (timeAfterSpawn > spawnRate)
        {
            timeAfterSpawn = 0f;
            spawnRate = Random.Range(spawnRateMin, spawnRateMax);
            randomBullet = Random.Range(1, 4);

            GameObject bulletGo;
            switch (randomBullet)
            {
                case 1:
                    bulletGo = Instantiate(bulletPrefab,
                transform.position, transform.rotation);
                    bulletGo.transform.LookAt(target);
                    break;
                case 2:
                    bulletGo = Instantiate(SpreadPrefab,
                transform.position, transform.rotation);
                    bulletGo.transform.LookAt(target);
                    break;
                case 3:
                    bulletGo = Instantiate(InductionPrefab,
                transform.position, transform.rotation);
                    bulletGo.transform.LookAt(target);
                    break;


            }
        }

    }
}

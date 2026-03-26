using UnityEngine;

public class speedup : MonoBehaviour
{
    public float boostSpeed = 20f;
    public float boostDuration = 3f; 


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerController player = other.GetComponent<PlayerController>();
            player.StartCoroutine(player.SpeedBoostCoroutine(boostSpeed, boostDuration));
            Destroy(gameObject);
        }
    }
}
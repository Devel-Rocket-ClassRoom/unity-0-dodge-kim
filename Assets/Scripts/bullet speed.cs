using System.Collections;
using UnityEngine;

public class bulletspeed : MonoBehaviour
{
    public float slowMultiplier = 0.3f;  // 탄환 속도를 30%로 감소
    public float slowDuration = 3f;      // 지속 시간 (초)

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(SlowBulletsCoroutine());
            Destroy(gameObject);
        }
    }

    private IEnumerator SlowBulletsCoroutine()
    {
        // ✅ 현재 씬의 모든 Bullet, SpreadBullet, inductionBullet 속도 감소
        ApplySpeedToAllBullets(slowMultiplier);
        yield return new WaitForSeconds(slowDuration);
        // 지속 시간 후 복구 (이미 사라진 탄환은 무시됨)
        ApplySpeedToAllBullets(1f / slowMultiplier);
    }

    private void ApplySpeedToAllBullets(float multiplier)
    {
        foreach (Bullet b in FindObjectsByType<Bullet>(FindObjectsSortMode.None))
            b.speed *= multiplier;

        foreach (SpreadBullet sb in FindObjectsByType<SpreadBullet>(FindObjectsSortMode.None))
            sb.speed *= multiplier;

        foreach (inductionBullet ib in FindObjectsByType<inductionBullet>(FindObjectsSortMode.None))
            ib.speed *= multiplier;
    }
}
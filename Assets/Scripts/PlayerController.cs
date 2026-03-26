using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 8f;

    private Rigidbody rigidBody;

    public GameManager gameManager;

    public int health = 3;
    private bool isInvincible = false;
    private float invincibilityDuration = 2f;

    Renderer playerRenderer; // SpriteRenderer 대신 Renderer 사용 (3D 오브젝트 대응)

    private void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
        // SpriteRenderer 또는 MeshRenderer 자동 감지
        playerRenderer = GetComponent<Renderer>();
    }

    private void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 direction = new Vector3(h, 0f, v);
        direction = Vector3.ClampMagnitude(direction, 1f);
        rigidBody.linearVelocity = direction * speed;
    }

    public void Die()
    {
        gameObject.SetActive(false);
        gameManager.EndGame();
    }

    public void Damage()
    {
        // 무적 상태면 데미지 무시
        if (isInvincible) return;

        health--;
        gameManager.UpdateHealthUI(health); // UI 갱신

        if (health <= 0)
        {
            Die();
        }
        else
        {
            // 무적 + 깜빡임 시작
            StartCoroutine(InvincibilityCoroutine());
        }
    }

    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        float elapsed = 0f;
        while (elapsed < invincibilityDuration)
        {
            // 깜빡임: 0.1초 간격으로 투명/불투명 반복
            SetRendererAlpha(0f);
            yield return new WaitForSeconds(0.1f);
            SetRendererAlpha(1f);
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.2f;
        }

        // 무적 종료 후 완전히 보이게
        SetRendererAlpha(1f);
        isInvincible = false;
    }

    private void SetRendererAlpha(float alpha)
    {
        if (playerRenderer != null)
        {
            Color c = playerRenderer.material.color;
            c.a = alpha;
            playerRenderer.material.color = c;
        }
    }

    // 속도 일시 증가 아이템용 코루틴
    public IEnumerator SpeedBoostCoroutine(float boostSpeed, float duration)
    {
        float originalSpeed = speed;
        speed = boostSpeed;
        yield return new WaitForSeconds(duration);
        speed = originalSpeed;
    }
}

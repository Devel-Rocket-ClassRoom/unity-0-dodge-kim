using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject gameoverText;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI recordText;
    public TextMeshProUGUI healthText; // ✅ HP UI 추가 (Inspector에서 연결)

    public GameObject SpeedUPitem;
    public GameObject bulletitem;
    public GameObject clearitem;

    public float suviveTime;
    private bool isGameover;

    private float spawnRate = 5f;
    private float timeAfterSpawn;
    private int RandomItem;

    void Start()
    {
        suviveTime = 0;
        isGameover = false;
        gameoverText.SetActive(false);
        UpdateHealthUI(3); // 초기 HP 표시
    }

    private void Update()
    {
        if (isGameover)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene("Dodge");
            }
            return;
        }

        // ✅ 중복 호출 제거 (이전엔 if/else + 아래에 한 번 더 호출되는 버그 있었음)
        ItemSpawn();
        suviveTime += Time.deltaTime;
        timeText.text = $"Time: {suviveTime:F1}";
    }

    public void EndGame()
    {
        isGameover = true;
        gameoverText.SetActive(true);

        float bestRecord = PlayerPrefs.GetFloat("BestRecord");
        if (suviveTime > bestRecord)
        {
            bestRecord = suviveTime;
            PlayerPrefs.SetFloat("BestRecord", bestRecord);
        }
        recordText.text = $"Best Record: {bestRecord:F1}";
    }

    // ✅ HP UI 갱신 메서드 (PlayerController에서 호출)
    public void UpdateHealthUI(int currentHealth)
    {
        if (healthText != null)
            healthText.text = $"HP: {currentHealth}";
    }

    public void ItemSpawn()
    {
        timeAfterSpawn += Time.deltaTime;

        if (timeAfterSpawn > spawnRate)
        {
            timeAfterSpawn = 0f;

            float x = Random.Range(-10f, 10f);
            float z = Random.Range(-10f, 10f);
            Vector3 spawnPos = new Vector3(x, 1f, z);

            RandomItem = Random.Range(1, 4);

            switch (RandomItem)
            {
                case 1:
                    Instantiate(SpeedUPitem, spawnPos, Quaternion.identity);
                    break;
                case 2:
                    Instantiate(bulletitem, spawnPos, Quaternion.identity);
                    break;
                case 3:
                    Instantiate(clearitem, spawnPos, Quaternion.identity);
                    break;
            }
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    
    // ... sisanya tetap

    [Header("CONFIG (sama dengan game.js)")]
    public float duration = 60f;
    public float playerSpeed = 9.5f;
    public float spawnEvery = 0.6f;
    [Range(0f, 1f)]
    public float meteorChance = 0.24f;
    public int starScore = 10;

    [Header("Kecepatan jatuh (unit/detik)")]
    public float baseFallSpeed = 2.9f;
    public float fallAcceleration = 0.045f;
    public float fallRandom = 1.45f;

    [Header("Prefab & area kemunculan")]
    public FallingItem starPrefab;
    public FallingItem meteorPrefab;
    public float spawnHalfWidth = 8.3f;
    public float spawnY = 5.6f;

    [Header("UI (TextMeshPro)")]
    public GameObject startButton;   // <- tambah ini (objek tombol Mulai)
    public TMP_Text scoreText;
    
    public TMP_Text livesText;
    public TMP_Text timeText;
    public TMP_Text statusText;
    public TMP_Text startButtonLabel;
    public GameObject messagePanel;
    public TMP_Text messageTitle;
    public TMP_Text messageBody;

    public bool IsRunning { get; private set; }

    int score;
    int lives = 3;
    float elapsed;
    float spawnTimer;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        UpdateHud();
        ShowMessage("Siap menangkap bintang?", "Klik Mulai permainan");
        
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;
        if (kb != null &&
            ((kb.enterKey != null && kb.enterKey.wasPressedThisFrame) ||
             (kb.numpadEnterKey != null && kb.numpadEnterKey.wasPressedThisFrame)))
        {
            StartGame();
        }

        if (!IsRunning) return;

        elapsed += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnEvery)
        {
            spawnTimer = 0f;
            Spawn();
        }

        UpdateHud();

        if (elapsed >= duration)
            EndGame();
    }

    void Spawn()
    {
        bool isMeteor = Random.value < meteorChance;
        FallingItem prefab = isMeteor ? meteorPrefab : starPrefab;
        if (prefab == null) return;

        Vector3 pos = new Vector3(Random.Range(-spawnHalfWidth, spawnHalfWidth), spawnY, 0f);
        FallingItem item = Instantiate(prefab, pos, Quaternion.identity);
        item.fallSpeed = baseFallSpeed + elapsed * fallAcceleration + Random.value * fallRandom;
    }

    public void Catch(FallingItem item)
    {
        if (!IsRunning || item == null) return;

        if (item.isMeteor) lives--;
        else score += starScore;

        Destroy(item.gameObject);
        UpdateHud();

        if (lives <= 0)
            EndGame();
    }

    public void StartGame()
    {
        

        foreach (FallingItem item in FindObjectsByType<FallingItem>(FindObjectsSortMode.None))
            Destroy(item.gameObject);

        IsRunning = true;


        score = 0;
        lives = 3;
        elapsed = 0f;
        spawnTimer = 0f;
        IsRunning = true;

        if (startButton != null) startButton.SetActive(false);
        if (messagePanel != null) messagePanel.SetActive(false);
        if (startButtonLabel != null) startButtonLabel.text = "Mulai ulang";
        SetStatus("Permainan berlangsung. Tangkap bintang kuning!");
        UpdateHud();
    }

    void EndGame()
    {
        IsRunning = false;
        if (startButton != null) startButton.SetActive(true);
        ShowMessage("Permainan selesai", "Skor akhir: " + score);
        SetStatus("Selesai! Skor akhir " + score + ". Tekan Mulai ulang untuk mencoba lagi.");
        UpdateHud();
    }

    void UpdateHud()
    {
        if (scoreText != null) scoreText.text = "Skor " + score;
        if (livesText != null) livesText.text = "Nyawa " + lives;
        if (timeText != null) timeText.text = Mathf.CeilToInt(Mathf.Max(0f, duration - elapsed)) + " detik";
    }

    void ShowMessage(string title, string body)
    {
        if (messagePanel != null) messagePanel.SetActive(true);
        if (messageTitle != null) messageTitle.text = title;
        if (messageBody != null) messageBody.text = body;
    }

    void SetStatus(string text)
    {
        if (statusText != null) statusText.text = text;
    }
}
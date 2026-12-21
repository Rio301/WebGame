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
    public int starScore = 10;

    [System.Serializable]
    public class Difficulty
    {
        public string name;
        public float spawnEvery;
        [Range(0f, 1f)] public float meteorChance;
        public float fallMultiplier;
    }

    [Header("Tingkat kesulitan (0 Mudah, 1 Normal, 2 Sulit)")]
    public Difficulty[] difficulties =
    {
        new Difficulty { name = "Mudah",  spawnEvery = 0.8f,  meteorChance = 0.16f, fallMultiplier = 0.8f },
        new Difficulty { name = "Normal", spawnEvery = 0.6f,  meteorChance = 0.24f, fallMultiplier = 1f },
        new Difficulty { name = "Sulit",  spawnEvery = 0.42f, meteorChance = 0.34f, fallMultiplier = 1.3f },
    };
    public GameObject difficultyUI;   // Dropdown pilihan, disembunyikan saat bermain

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
    public bool IsPaused { get; private set; }

    int difficultyIndex = 1;   // Normal
    Difficulty Current => difficulties[difficultyIndex];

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

    void OnDestroy()
    {
        Time.timeScale = 1f;   // timeScale tidak ikut reset saat ganti scene
    }

    void Start()
    {
        Time.timeScale = 1f;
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

        if (kb != null && (kb.escapeKey.wasPressedThisFrame || kb.pKey.wasPressedThisFrame))
            TogglePause();

        if (!IsRunning || IsPaused) return;

        elapsed += Time.deltaTime;
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= Current.spawnEvery)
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
        bool isMeteor = Random.value < Current.meteorChance;
        FallingItem prefab = isMeteor ? meteorPrefab : starPrefab;
        if (prefab == null) return;

        Vector3 pos = new Vector3(Random.Range(-spawnHalfWidth, spawnHalfWidth), spawnY, 0f);
        FallingItem item = Instantiate(prefab, pos, Quaternion.identity);
        item.fallSpeed = (baseFallSpeed + elapsed * fallAcceleration + Random.value * fallRandom) * Current.fallMultiplier;
    }

    // Hubungkan ke Dropdown > On Value Changed (bagian Dynamic int)
    public void SetDifficulty(int index)
    {
        if (IsRunning) return;
        difficultyIndex = Mathf.Clamp(index, 0, difficulties.Length - 1);
    }

    // Dipanggil juga oleh tombol Pause di layar
    public void TogglePause()
    {
        if (!IsRunning) return;

        IsPaused = !IsPaused;
        Time.timeScale = IsPaused ? 0f : 1f;

        if (IsPaused) ShowMessage("Jeda", "Tekan P / Esc untuk lanjut");
        else if (messagePanel != null) messagePanel.SetActive(false);
    }

    // blocked = meteor ditahan pemain penahan
    public void Catch(FallingItem item, bool blocked)
    {
        if (!IsRunning || item == null) return;

        if (!item.isMeteor) score += starScore;
        else if (!blocked) lives--;

        Destroy(item.gameObject);
        UpdateHud();

        if (lives <= 0)
            EndGame();
    }

    public void StartGame()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        foreach (FallingItem item in FindObjectsByType<FallingItem>(FindObjectsSortMode.None))
            Destroy(item.gameObject);

        score = 0;
        lives = 3;
        elapsed = 0f;
        spawnTimer = 0f;
        IsRunning = true;

        if (startButton != null) startButton.SetActive(false);
        if (difficultyUI != null) difficultyUI.SetActive(false);
        if (messagePanel != null) messagePanel.SetActive(false);
        if (startButtonLabel != null) startButtonLabel.text = "Mulai ulang";
        SetStatus("Level " + Current.name + ". Tangkap bintang kuning!");
        UpdateHud();
    }

    void EndGame()
    {
        IsRunning = false;
        if (startButton != null) startButton.SetActive(true);
        if (difficultyUI != null) difficultyUI.SetActive(true);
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
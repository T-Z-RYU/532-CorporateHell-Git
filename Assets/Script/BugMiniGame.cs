using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BugMiniGame : MonoBehaviour
{
    [Header("UI/场景引用（不滚动）")]
    public RectTransform playArea;     // 弹幕与虫子都在这里生成（固定区域）
    public GameObject bugPrefab;       // 你的虫子预制体（顶层 UI + 挂 Bug.cs）
    public GameObject danmakuPrefab;   // 弹幕预制体（根=RectTransform，含 TMP_Text）

    [Header("HUD（可选）")]
    public TMP_Text timerText;         // 剩余时间（秒）
    public TMP_Text clicksText;        // 剩余可点击弹幕次数
    public TMP_Text killedText;        // 已击杀 / 目标
    public Button exitButton;        // 退出按钮（可选）

    [Header("玩法参数")]
    public float totalTime = 30f;      // 限时
    public int clickQuota = 6;         // 可点击“目标弹幕”的次数（生成虫子次数上限）
    public int targetBugsToKill = 6;   // 需要击杀虫子数量

    [Header("弹幕生成（固定画面）")]
    public Vector2 spawnIntervalRange = new Vector2(0.25f, 0.6f);
    public float minSpeed = 180f;
    public float maxSpeed = 260f;
    [Range(1, 12)] public int lanes = 6;
    [Range(0f, 1f)] public float targetProbability = 0.35f;  // 每条弹幕成为“目标弹幕”的概率
    public string[] danmakuTexts = { "前排围观", "好耶~", "？？？", "妙啊", "这波稳了", "hh", "有东西", "顶！" };

    [Header("视觉")]
    public Color normalColor = new Color(1, 1, 1, 0.85f);
    public Color targetColor = new Color(1, 0.45f, 0.45f, 0.95f);

    // 运行态
    float _timeLeft;
    bool _running;
    float _spawnTimer;
    int _clicksLeft;
    int _killed;
    readonly List<DanmakuLine> _danmakus = new();

    void Awake()
    {
        if (exitButton)
        {
            exitButton.onClick.RemoveAllListeners();
            exitButton.onClick.AddListener(ExitUI);
        }
    }

    void OnEnable()
    {
        Bug.OnAnyBugKilled += OnBugKilled;
        StartGame();
    }

    void OnDisable()
    {
        Bug.OnAnyBugKilled -= OnBugKilled;
    }

    public void StartGame()
    {
        if (playArea == null || danmakuPrefab == null || bugPrefab == null)
        {
            Debug.LogError("[BugMiniGame] 需要设置 playArea / danmakuPrefab / bugPrefab。");
            return;
        }

        ClearAllDanmaku();

        _timeLeft = Mathf.Max(1f, totalTime);
        _running = true;
        _clicksLeft = Mathf.Max(0, clickQuota);
        _killed = 0;
        _spawnTimer = Random.Range(spawnIntervalRange.x, spawnIntervalRange.y);

        RefreshHUD();
    }

    void Update()
    {
        if (!_running) return;

        _timeLeft -= Time.unscaledDeltaTime;
        if (_timeLeft <= 0f)
        {
            _timeLeft = 0f;
            _running = false;
            EndGame();
        }

        _spawnTimer -= Time.unscaledDeltaTime;
        if (_spawnTimer <= 0f)
        {
            SpawnDanmaku();
            _spawnTimer = Random.Range(spawnIntervalRange.x, spawnIntervalRange.y);
        }

        RefreshHUD();
    }

    void EndGame()
    {
        // 结束：你可以在这里弹出胜/负提示
        // Debug.Log(_killed >= targetBugsToKill ? "WIN" : "TIME UP");
        // ExitUI(); // 若希望时间到自动关闭
    }

    void RefreshHUD()
    {
        if (timerText) timerText.text = Mathf.CeilToInt(_timeLeft).ToString();
        if (clicksText) clicksText.text = _clicksLeft.ToString();
        if (killedText) killedText.text = $"{_killed}/{targetBugsToKill}";
    }

    // ======= 弹幕 =======
    void SpawnDanmaku()
    {
        float h = playArea.rect.height;
        float laneStep = h / Mathf.Max(1, lanes);
        int laneIdx = Random.Range(0, lanes);
        float y = h * 0.5f - laneStep * 0.5f - laneStep * laneIdx;

        var go = Instantiate(danmakuPrefab, playArea);
        var rt = go.transform as RectTransform;
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        float startX = -playArea.rect.width * 0.55f;
        rt.anchoredPosition = new Vector2(startX, y);

        var dl = go.GetComponent<DanmakuLine>();
        if (!dl) dl = go.AddComponent<DanmakuLine>();

        string txt = (danmakuTexts != null && danmakuTexts.Length > 0)
            ? danmakuTexts[Random.Range(0, danmakuTexts.Length)]
            : "弹幕";

        bool isTarget = Random.value < targetProbability;

        dl.Init(this, playArea, txt, isTarget, Random.Range(minSpeed, maxSpeed), normalColor, targetColor);
        _danmakus.Add(dl);
    }

    // 弹幕被点击（只有目标弹幕有效）
    public void OnDanmakuClicked(DanmakuLine line, Vector2 anchoredPos)
    {
        if (!_running) return;
        if (!line.IsTarget) return;
        if (_clicksLeft <= 0) return;

        _clicksLeft--;

        // 在该位置生成一只虫子
        var go = Instantiate(bugPrefab, playArea);
        var bugRT = go.transform as RectTransform;
        bugRT.anchorMin = bugRT.anchorMax = new Vector2(0.5f, 0.5f);
        bugRT.pivot = new Vector2(0.5f, 0.5f);
        bugRT.anchoredPosition = anchoredPos;

        var bug = go.GetComponent<Bug>();
        if (bug) bug.Configure(playArea, bugSpeed: 260f, edgePadding: 20f);
    }

    // 杀死虫子
    void OnBugKilled(Bug b)
    {
        if (!_running) return;

        _killed = Mathf.Min(targetBugsToKill, _killed + 1);
        RefreshHUD();

        if (_killed >= targetBugsToKill)
        {
            _running = false;
            EndGame();
        }
    }

    void ClearAllDanmaku()
    {
        foreach (var d in _danmakus) if (d) Destroy(d.gameObject);
        _danmakus.Clear();
    }

    // ======= 方案A：零依赖 PlayerScript，安全退出 =======
    public void ExitUI()
    {
        _running = false;

        // 如果场景里有名为 "Player" 的物体，且上面实现了 UnFreezePlayer()，就会调用；否则忽略
        var player = GameObject.Find("Player");
        if (player != null)
            player.SendMessage("UnFreezePlayer", SendMessageOptions.DontRequireReceiver);

        gameObject.SetActive(false);
    }
}

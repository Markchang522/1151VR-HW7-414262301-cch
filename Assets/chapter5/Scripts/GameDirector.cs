using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // 用到 UI 就要記得加這一行
using UnityEngine.SceneManagement;

// 導演：更新 UI、接收角色通知更新分數、時間結束後停止遊戲
public class GameDirector : MonoBehaviour
{
    [Header("規則")]
    public float timeLimit = 60.0f;   // 倒數秒數

    [Header("UI")]
    public Text moneyText;            // 所持金錢數 Money
    public Text timerText;            // 倒數時間 Timer
    public GameObject resultPanel;    // 時間到時顯示
    public Text resultText;

    int money = 0;
    float time;
    bool isPlaying = true;

    // 給其他腳本查詢遊戲是否進行中
    public bool IsPlaying
    {
        get { return this.isPlaying; }
    }

    void Start()
    {
        this.time = this.timeLimit;
        this.resultPanel.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (!this.isPlaying) return;

        // 倒數
        this.time -= Time.deltaTime;
        if (this.time <= 0)
        {
            this.time = 0;
            GameOver();
        }
        UpdateUI();
    }

    // 角色接住硬幣時呼叫
    public void GetMoney(int value)
    {
        if (!this.isPlaying) return;
        this.money += value;
        UpdateUI();
    }

    void UpdateUI()
    {
        this.moneyText.text = "Money: " + this.money.ToString("N0");
        this.timerText.text = "Time: " + Mathf.CeilToInt(this.time).ToString();
    }

    // 時間結束：停止遊戲
    void GameOver()
    {
        this.isPlaying = false;

        // 角色不能再移動
        GameObject.Find("player").GetComponent<PlayerController>().enabled = false;

        this.resultText.text = "TIME UP!\nMoney: " + this.money.ToString("N0");
        this.resultPanel.SetActive(true);
    }

    // 「再玩一次」按鈕
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

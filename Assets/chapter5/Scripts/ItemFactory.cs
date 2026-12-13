using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 產生器（Factory）：每隔一定時間、在上方隨機位置產生金幣 / 銀幣 / 銅幣
// 可調整參數：Interval（間隔）、Speed（速度）、Rate（各硬幣出現機率）
public class ItemFactory : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject goldPrefab;    // 金幣 1000 元
    public GameObject silverPrefab;  // 銀幣 100 元
    public GameObject copperPrefab;  // 銅幣 10 元

    [Header("Interval：每隔幾秒產生一個")]
    [Min(0.05f)] public float interval = 0.8f;

    [Header("Speed：落下速度（每秒）")]
    [Min(0.1f)] public float speed = 4.0f;

    [Header("Rate：出現機率（權重，會自動換算成比例）")]
    [Min(0)] public float goldRate = 1;
    [Min(0)] public float silverRate = 3;
    [Min(0)] public float copperRate = 6;

    [Header("產生位置")]
    public float rangeX = 6.0f;      // 左右隨機範圍：-rangeX ~ +rangeX
    public float spawnHeight = 9.0f; // 從多高開始掉

    GameDirector director;
    float delta = 0;

    void Start()
    {
        this.director = GameObject.Find("GameDirector").GetComponent<GameDirector>();
    }

    void Update()
    {
        // 時間結束後不再產生
        if (!this.director.IsPlaying) return;

        this.delta += Time.deltaTime;
        if (this.delta > this.interval)
        {
            this.delta = 0;

            GameObject prefab = PickPrefab();
            if (prefab == null) return;

            GameObject go = Instantiate(prefab);

            // 隨機位置：由左至右隨機
            float px = Random.Range(-this.rangeX, this.rangeX);
            go.transform.position = new Vector3(px, this.spawnHeight, 0);

            go.GetComponent<ItemController>().speed = this.speed;
        }
    }

    // 依 Rate 權重隨機選一種硬幣
    GameObject PickPrefab()
    {
        float total = this.goldRate + this.silverRate + this.copperRate;
        if (total <= 0) return null;

        float r = Random.Range(0f, total);
        if (r < this.goldRate) return this.goldPrefab;
        if (r < this.goldRate + this.silverRate) return this.silverPrefab;
        return this.copperPrefab;
    }
}

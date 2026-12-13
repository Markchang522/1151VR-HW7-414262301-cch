using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 3D 掉落物（金幣 / 銀幣 / 銅幣）
// 功能：從上方往下掉落、掉出畫面（落到地面以下）自動 Destroy、被角色接住時觸發事件
// 需要：Collider（勾選 Is Trigger）+ Rigidbody（Is Kinematic）
public class ItemController : MonoBehaviour
{
    public int value = 10;          // 面額：金幣 1000、銀幣 100、銅幣 10（在 Prefab 上設定）
    public float speed = 4.0f;      // 落下速度（每秒），由 Factory 產生時指定
    public float spinSpeed = 180f;  // 旋轉速度（度/秒），讓硬幣看起來更立體
    public float destroyY = -0.5f;  // 低於這個高度就算沒接到，自動刪除

    GameDirector director;

    void Start()
    {
        this.director = GameObject.Find("GameDirector").GetComponent<GameDirector>();
    }

    void Update()
    {
        // 時間結束後停止移動
        if (!this.director.IsPlaying) return;

        // 從上方往下掉落（世界座標的 -Y 方向）
        transform.Translate(0, -this.speed * Time.deltaTime, 0, Space.World);

        // 繞世界的 Y 軸旋轉
        transform.Rotate(0, this.spinSpeed * Time.deltaTime, 0, Space.World);

        // 掉出畫面自動 Destroy
        if (transform.position.y < this.destroyY)
        {
            Destroy(gameObject);
        }
    }

    // 3D 碰撞偵測：碰到角色的 Collider 時由物理引擎呼叫
    void OnTriggerEnter(Collider other)
    {
        if (!this.director.IsPlaying) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            // 被角色接住 → 觸發事件：通知角色，角色再通知導演加錢
            player.OnCatch(this.value);
            Destroy(gameObject);
        }
    }
}

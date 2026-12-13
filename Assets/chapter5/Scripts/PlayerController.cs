using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // 專案使用新版 Input System（舊版 Input 類別已停用）

// 3D 角色：左右移動、接住掉落物時通知導演
// 需要：Collider + Rigidbody（Is Kinematic），掉落物的 Trigger 才偵測得到
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 8.0f;  // 鍵盤按住時的移動速度（每秒）
    public float step = 2.0f;       // 畫面按鈕每按一次移動的距離
    public float rangeX = 6.5f;     // 可移動範圍：-rangeX ~ +rangeX

    GameDirector director;

    void Start()
    {
        Application.targetFrameRate = 60;
        this.director = GameObject.Find("GameDirector").GetComponent<GameDirector>();
    }

    void Update()
    {
        // 鍵盤：按住 ← → 或 A D 持續移動
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        float dir = 0;
        if (kb.leftArrowKey.isPressed || kb.aKey.isPressed) dir -= 1;
        if (kb.rightArrowKey.isPressed || kb.dKey.isPressed) dir += 1;

        if (dir != 0)
        {
            Move(dir * this.moveSpeed * Time.deltaTime);
        }
    }

    // 畫面上的左按鈕
    public void LButtonDown()
    {
        Move(-this.step);
    }

    // 畫面上的右按鈕
    public void RButtonDown()
    {
        Move(this.step);
    }

    void Move(float dx)
    {
        // 遊戲結束後（腳本被停用）按鈕也不能動
        if (!this.enabled) return;

        Vector3 p = transform.position;
        p.x = Mathf.Clamp(p.x + dx, -this.rangeX, this.rangeX);
        transform.position = p;
    }

    // 掉落物被接住時由 ItemController 呼叫 → 通知導演更新分數
    public void OnCatch(int value)
    {
        this.director.GetMoney(value);
    }
}

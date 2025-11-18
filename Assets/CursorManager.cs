using UnityEngine;

public class CursorManager : MonoBehaviour
{
    void Start()
    {
        // 游戏开始时，默认锁定光标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 核心逻辑：
        // 只要玩家【按住】左Alt键，我们就解锁光标。
        // 否则（即玩家没有按住，或者释放了），我们就锁定光标。

        if (Input.GetKey(KeyCode.LeftAlt))
        {
            // 按住Alt时：解锁并显示光标
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // 释放Alt时：锁定并隐藏光标
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}

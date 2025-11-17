using UnityEngine;

public class UIController : MonoBehaviour
{
    public void CallGameManagerToLoadNextLevel()
    {
        // 通过单例模式，轻松找到 GameManager 并调用它的函数
        GameManager.instance.LoadNextLevel();
    }
}

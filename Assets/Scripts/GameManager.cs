// 1. 引用场景管理所需的命名空间
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public GameObject startMenuUI;
    public void StartGame()
    {
        Debug.Log("游戏开始！");

        // 1. 找到玩家的移动脚本并启用它
        PlayerMovement playerMovementScript = FindObjectOfType<PlayerMovement>();
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = true;
        }

        // 2. 隐藏开始菜单
        if (startMenuUI != null)
        {
            startMenuUI.SetActive(false);
        }
    }

    // 2. 创建一个公开的、静态的变量，用于全局访问唯一的GameManager实例
    public static GameManager instance;
    public float delayBeforeRestart = 1f;
    public GameObject completelevelUI;
    // 创建一个开关，初始为false，表示关卡尚未完成
    private bool isLevelCompleted = false;
    public GameObject gameOverUI;
    public void CompleteLevel()
    {
        if (isLevelCompleted) return; // 如果关卡已经完成，直接返回，防止重复调用
        isLevelCompleted = true; // 设置关卡完成标志为true
        Debug.Log("LEVEL COMPLETE!");
        completelevelUI.SetActive(true);
        PlayerMovement playermovementscript = FindObjectOfType<PlayerMovement>();
        if (playermovementscript != null)
        {
            Debug.Log("playerlocked");
            playermovementscript.enabled = false; // 禁用玩家移动脚本
            Rigidbody playerRb = playermovementscript.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                // 立刻将刚体的速度和旋转速度清零
                playerRb.velocity = Vector3.zero;
                playerRb.angularVelocity = Vector3.zero;
            }
        }
    }
    public void RestartLevel()
    {
        Debug.Log("重新开始本关...");
        // 重新加载当前的活动场景
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // 这个函数将给“退出游戏”按钮使用
    public void QuitGame()
    {
        Debug.Log("退出游戏...");

        // 在编辑器模式下，这行代码不会关闭Unity，但会停止播放
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                    // 在最终打包的游戏中，这行代码会关闭游戏程序
                    Application.Quit();
        #endif
    }
    public void FreezeGameTime()
    {
        Debug.Log("游戏时间已冻结！");
        Time.timeScale = 0f;
    }
    public void LoadNextLevel()
    {
        Debug.Log("动画事件触发！加载下一关...");
        // 假设你的下一个场景名叫 "Level2"
        // 请确保在 File -> Build Settings... 中添加了这个场景
        SceneManager.LoadScene("Level1");
    }
    // 3. Awake函数会在游戏开始时、任何Start函数之前被调用
    private void Awake()
    {
        // 检查是否已经存在一个实例
        if (instance != null)
        {
            // 如果已经存在，说明场景中重复放置了GameManager，这是个错误
            Debug.LogError("场景中发现了不止一个GameManager！销毁这个新的。");
            Destroy(gameObject);
            return;
        }

        // 如果不存在实例，就把自己赋值给这个静态变量，让自己成为那个唯一的单例
        instance = this;
    }

    // --- 教程的功能逻辑部分 ---

    // 4. 用来防止重启函数被多次调用的开关
    bool gameHasEnded = false;

    // 5. 游戏结束的公共函数，现在可以被任何脚本通过 GameManager.instance.EndGame() 调用
    public void EndGame()
    {
        if (gameHasEnded == false)
        {
            gameHasEnded = true;
            Debug.Log("GAME OVER");
            gameOverUI.SetActive(true);
            // 教程里的重启逻辑，完全保留
            Invoke("Restart", delayBeforeRestart);
        }
    }

    // 6. 重新加载场景的函数
    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
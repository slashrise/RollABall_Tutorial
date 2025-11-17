using UnityEngine;

public class EndTrigger : MonoBehaviour
{
    void OnTriggerEnter()
    {
        // 直接通过全局单例实例调用CompleteLevel，无需提前赋值
        GameManager.instance.CompleteLevel();
    }
}

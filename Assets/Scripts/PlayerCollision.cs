using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    // public GameManager gameManager; // <-- 不再需要这一行了！
    public PlayerMovement movement;
    void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.tag == "Obstacle")
        {
            movement.enabled = false;
            // 直接通过全局单例实例调用EndGame，无需提前赋值
            GameManager.instance.EndGame();
        }
    }
}
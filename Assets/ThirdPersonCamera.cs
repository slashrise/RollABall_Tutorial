using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    // --- 公开变量，用于在Inspector中调整 ---
    public Transform player;          // 玩家的Transform，摄像机将围绕它旋转
    public float distance = 5.0f;     // 摄像机与玩家的距离
    public float height = 2.0f;       // 摄像机相对于玩家的高度
    public float sensitivity = 200f;  // 鼠标旋转灵敏度
    public Transform lookAtTarget;
    public float pitchMin = -30.0f; // 最小俯角
    public float pitchMax = 60.0f;  // 最大仰角
    // --- 私有变量 ---
    private float currentYaw = 0.0f;  // 当前的水平旋转角度 (Yaw)
    private float currentPitch = 0.0f;
    void Update()
    {
        // 获取鼠标水平方向的移动
        currentYaw += Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;

        // 【新增】获取鼠标垂直方向的移动
        currentPitch -= Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // 【新增】限制垂直旋转的范围
        currentPitch = Mathf.Clamp(currentPitch, pitchMin, pitchMax);
    }

    void LateUpdate()
    {
        // LateUpdate确保摄像机的更新在玩家所有移动更新之后执行，避免抖动

        // 1. 计算摄像机的旋转
        // Quaternion.Euler可以根据欧拉角（我们熟悉的角度）创建一个旋转
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0);
        // 2. 计算摄像机应该在的位置
        // 从玩家位置开始，向后退distance的距离，然后抬高height的距离
        Vector3 targetPosition = player.position - (rotation * Vector3.forward * distance) + (Vector3.up * height);

        // 3. 将摄像机移动到目标位置
        transform.position = targetPosition;

        // 4. 让摄像机始终朝向目标
        transform.LookAt(lookAtTarget.position);
    }
}
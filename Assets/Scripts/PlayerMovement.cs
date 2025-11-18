using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    private Vector3 moveInput;
    public float jumpForce = 5f; // 定义跳跃的力度

    // --- 用于地面检测的变量 ---
    public Transform groundCheck;     // 一个空物体，用来标记玩家脚底的位置
    public float groundDistance = 0.4f; // 检测球体的半径
    public LayerMask groundMask;      // 定义哪个图层是“地面”
    public float moveSpeed = 10f;
    public Transform cam;
    public float turnSpeed = 15f;
    // --- 私有变量 ---
    private bool isGrounded; // 用来存储玩家是否在地面上
    void Update()
    {
        // --- 原有的移动输入代码保持不变 ---
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");
        moveInput = new Vector3(horizontalInput, 0, verticalInput);

        // --- 【新增】地面检测 ---
        // 在groundCheck的位置创建一个看不见的、半径为groundDistance的小球，
        // 如果这个小球碰到了任何属于groundMask图层的东西，isGrounded就为true。
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        // --- 【新增】跳跃输入检测 ---
        // 如果玩家按下了“Jump”按钮（默认为空格键）并且他确实在地面上
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            // 给刚体一个向上的、瞬时的力（脉冲力）
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
        }
    }

    void FixedUpdate()
    {
        // --- 【核心改造】 ---

        // 1. 获取摄像机的前方向和右方向
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        // 2. 将方向投影到水平面上，避免因摄像机俯仰角影响移动
        //    这是非常重要的一步，可以防止角色往天上或地下移动
        camForward.y = 0;
        camRight.y = 0;
        camForward.Normalize(); // 重新归一化，确保向量长度为1
        camRight.Normalize();

        // 3. 根据摄像机方向和玩家的输入（moveInput），计算最终的移动方向
        //    moveInput.z 代表前后输入(W/S), moveInput.x 代表左右输入(A/D)
        Vector3 moveDirection = camForward * moveInput.z + camRight * moveInput.x;

        // 4. 计算最终的速度向量
        Vector3 moveVelocity = moveDirection * moveSpeed;

        // 5. 【重要】保留刚体当前的垂直速度（为了跳跃和重力）
        moveVelocity.y = rb.velocity.y;

        // 6. 将计算出的最终速度应用到刚体上
        rb.velocity = moveVelocity;

        // 1. 只有在玩家有输入（即正在移动）时，才进行转向
        //    我们检查moveDirection是否是一个零向量（即玩家没有按方向键）
        if (moveDirection != Vector3.zero)
        {
            // 2. 创建一个指向目标方向的旋转
            //    Quaternion.LookRotation可以根据一个“向前”的向量创建一个旋转
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);

            // 3. 使用Slerp（球面线性插值）让角色“平滑地”从当前旋转转向目标旋转
            //    这比直接赋值(transform.rotation = targetRotation)的效果要好得多，不会产生瞬转的僵硬感
            rb.rotation = Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime);
        }

        // --- 掉落判断保持不变 ---
        if (rb.position.y < -1f)
        {
            GameManager.instance.EndGame();
        }
    }
}
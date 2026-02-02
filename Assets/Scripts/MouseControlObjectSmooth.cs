using UnityEngine;

/// <summary>
/// 鼠标拖拽旋转+滚轮缩放
/// 挂载到目标3D物体，鼠标左键拖拽旋转，滚轮缩放
/// </summary>
public class MouseControlObjectSmooth : MonoBehaviour
{
    [Header("旋转设置")]
    [Tooltip("旋转灵敏度，值越大旋转越快")]
    public float rotateSensitivity = 2f;
    [Tooltip("旋转平滑系数（0~1），值越小越平滑，推荐0.1~0.3")]
    public float rotateSmooth = 0.2f; // 旋转平滑参数
    private Vector3 lastMousePos;
    private Vector3 currentRotateDelta; // 记录当前旋转增量，用于平滑

    public bool rotateX;

    [Header("缩放设置")]
    [Tooltip("缩放灵敏度，值越大缩放越快")]
    public float scaleSensitivity = 0.1f;
    [Tooltip("最小缩放比例，防止缩放过小")]
    public float minScale = 0.5f;
    [Tooltip("最大缩放比例，防止缩放过⼤")]
    public float maxScale = 3f;
    [Tooltip("缩放平滑速度，值越小越平滑，推荐0.5~2")]
    public float scaleSmoothSpeed = 1f;
    private Vector3 targetScale; // 缩放目标值（平滑阻尼的目标）
    private float scaleVelocityX; // 平滑阻尼的速度缓存（x轴）
    private float scaleVelocityY; // 平滑阻尼的速度缓存（y轴）
    private float scaleVelocityZ; // 平滑阻尼的速度缓存（z轴）

    private Vector3 defScale;
    private void Awake()
    {
        // 初始化缩放目标值为物体当前局部缩放，避免开局缩放跳变
        targetScale = transform.localScale;
        defScale = transform.localScale;
    }

    private void Update()
    {
        MouseSmoothRotate();
        MouseSmoothScrollScale();
    }

    private void OnEnable()
    {
        currentRotateDelta = Vector3.zero;
        transform.localScale = defScale;
        targetScale = defScale;
        transform.rotation = Quaternion.identity;
        scaleVelocityX = 0;
        scaleVelocityY = 0;
        scaleVelocityZ = 0;
    }

    /// <summary>
    /// 鼠标左键拖拽
    /// </summary>
    private void MouseSmoothRotate()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePos = Input.mousePosition;
            currentRotateDelta = Vector3.zero; // 按下鼠标时重置旋转增量
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 mouseDelta = Input.mousePosition - lastMousePos;
            // 计算原始旋转增量
            Vector3 targetRotateDelta = new Vector3(
                mouseDelta.y * rotateSensitivity,
                -mouseDelta.x * rotateSensitivity,
                0
            );
            // 平滑插值：将原始增量向目标增量靠近，rotateSmooth越小，平滑效果越强
            currentRotateDelta = Vector3.Lerp(currentRotateDelta, targetRotateDelta, rotateSmooth);

            // 应用平滑后的旋转增量
            if (rotateX)
                transform.Rotate(Vector3.right, currentRotateDelta.x, Space.World);
            transform.Rotate(Vector3.up, currentRotateDelta.y, Space.World);

            lastMousePos = Input.mousePosition;
        }
        else
        {
            // 松开鼠标后，让旋转增量逐步归0，防止松手后轻微卡顿
            currentRotateDelta = Vector3.Lerp(currentRotateDelta, Vector3.zero, rotateSmooth * 2);
        }
    }

    /// <summary>
    /// 鼠标滚轮
    /// </summary>
    private void MouseSmoothScrollScale()
    {
        float scrollValue = Input.GetAxis("Mouse ScrollWheel");
        if (scrollValue != 0)
        {
            Vector3 tempTarget = targetScale + Vector3.one * scrollValue * scaleSensitivity;
            tempTarget.x = Mathf.Clamp(tempTarget.x, minScale, maxScale);
            tempTarget.y = Mathf.Clamp(tempTarget.y, minScale, maxScale);
            tempTarget.z = Mathf.Clamp(tempTarget.z, minScale, maxScale);
            targetScale = tempTarget;
        }

        float smoothX = Mathf.SmoothDamp(transform.localScale.x, targetScale.x, ref scaleVelocityX, scaleSmoothSpeed);
        float smoothY = Mathf.SmoothDamp(transform.localScale.y, targetScale.y, ref scaleVelocityY, scaleSmoothSpeed);
        float smoothZ = Mathf.SmoothDamp(transform.localScale.z, targetScale.z, ref scaleVelocityZ, scaleSmoothSpeed);

        transform.localScale = new Vector3(smoothX, smoothY, smoothZ);
    }
}
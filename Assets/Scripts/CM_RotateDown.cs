using UnityEngine;
using System.Collections;

public class CM_RotateDown : MonoBehaviour
{
    [Header("核心设置")]
    public Transform pivotCenter;   // 旋转的中心点（Transform）
    public float duration = 2.0f;   // 整个过程耗时（秒）
    
    [Header("轨迹控制")]
    [Tooltip("起始角度：0度通常在X轴正方向(3点钟)，90度在Z轴正方向")]
    public float startAngle = 0f;   // 3点钟方向大概是0度
    [Tooltip("旋转总角度：正数为逆时针，负数为顺时针")]
    public float totalAngle = -180f; // 顺时针转180度到9点钟
    
    [Header("半径与高度")]
    public float startRadius = 5f;  // 开始时离中心的距离
    public float endRadius = 2f;    // 结束时离中心的距离（变小就是螺旋向里）
    public float heightDrop = 3f;   // 下降的总高度

    [Header("平滑度")]
    public bool useSmoothEase = false; // 勾选后会有起步加速、结尾减速的效果；不勾选则是绝对匀速
    
    public IEnumerator MoveRoutine()
    {
        float timer = 0f;
        
        // 记录开始时的Y高度
        float startY = transform.position.y;
        float endY = startY - heightDrop;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration; // 归一化时间 0~1

            // 如果想要更平滑的起止（非匀速），可以用SmoothStep
            float progress = useSmoothEase ? Mathf.SmoothStep(0, 1, t) : t;

            // 1. 计算当前角度 (线性插值)
            float currentAngleDeg = startAngle + (totalAngle * progress);
            float currentAngleRad = currentAngleDeg * Mathf.Deg2Rad; // 转成弧度

            // 2. 计算当前半径 (线性插值 - 实现螺旋靠近)
            float currentRadius = Mathf.Lerp(startRadius, endRadius, progress);

            // 3. 计算平面坐标 (极坐标转笛卡尔坐标)
            // 假设是在XZ平面上旋转
            float x = pivotCenter.position.x + Mathf.Cos(currentAngleRad) * currentRadius;
            float z = pivotCenter.position.z + Mathf.Sin(currentAngleRad) * currentRadius;

            // 4. 计算当前高度 (线性插值)
            float y = Mathf.Lerp(startY, endY, progress);

            // 应用位置
            transform.position = new Vector3(x, y, z);

            // 关键：确保自身Rotation不动 (或者你可以保持初始Rotation)
            // 如果你不希望它跟着转，这行其实可以不写，因为它本身就不会动
            // 但为了保险，可以强制锁定：
            // transform.rotation = initialRotation; 

            yield return null; // 等待下一帧
        }

        // 确保最后严丝合缝地停在终点计算值上
        // transform.rotation = initialRotation;
        // Debug.Log("运动结束");
    }

    // --- 可视化辅助功能 (非常重要！帮你不需要运行就能看到轨迹) ---
    private void OnDrawGizmos()
    {
        if (pivotCenter == null) return;

        // 1. 画出中心点
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(pivotCenter.position, 0.2f);

        // 2. 预览起点位置 (绿色) - 帮你找 Start Angle
        float startRad = startAngle * Mathf.Deg2Rad;
        float startX = pivotCenter.position.x + Mathf.Cos(startRad) * startRadius;
        float startZ = pivotCenter.position.z + Mathf.Sin(startRad) * startRadius;
        Vector3 startPos = new Vector3(startX, transform.position.y, startZ);

        Gizmos.color = Color.green;
        Gizmos.DrawLine(pivotCenter.position, startPos); // 画一条绿线指向起点
        Gizmos.DrawSphere(startPos, 0.3f); // 起点画个绿球

        // 3. 预览终点位置 (红色)
        float endRad = (startAngle + totalAngle) * Mathf.Deg2Rad;
        float endX = pivotCenter.position.x + Mathf.Cos(endRad) * endRadius;
        float endZ = pivotCenter.position.z + Mathf.Sin(endRad) * endRadius;
        Vector3 endPos = new Vector3(endX, transform.position.y - heightDrop, endZ);

        Gizmos.color = Color.red;
        Gizmos.DrawSphere(endPos, 0.3f); // 终点画个红球

        // 4. 画轨迹线 (黄色)
        Gizmos.color = Color.yellow;
        Vector3 prevPos = startPos;
        int segments = 50; 

        for (int i = 1; i <= segments; i++)
        {
            float t = (float)i / segments;
            float rad = (startAngle + (totalAngle * t)) * Mathf.Deg2Rad;
            float r = Mathf.Lerp(startRadius, endRadius, t);
            float h = transform.position.y - (heightDrop * t); // 这里的预览高度基于物体当前位置

            float x = pivotCenter.position.x + Mathf.Cos(rad) * r;
            float z = pivotCenter.position.z + Mathf.Sin(rad) * r;
            Vector3 currentPos = new Vector3(x, h, z);

            Gizmos.DrawLine(prevPos, currentPos);
            prevPos = currentPos;
        }
    }
}
using UnityEngine;

// 오브젝트를 로컬 Y축 기준으로 회전시킨다.
// 공전: 중심에 놓인 Pivot에 붙이면 자식(행성)이 중심을 기준으로 돈다.
// 자전: 행성 자체에 붙인다.
public class Rotator : MonoBehaviour
{
    [Tooltip("초당 회전 각도(도)")]
    public float degreesPerSecond = 10f;

    void Update()
    {
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
    }
}

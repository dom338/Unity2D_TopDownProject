using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public Transform Target;
    public float SmoothSpeed = 5f;
    public Vector3 Offset = new Vector3(0f, 0f, -10f);


    void LateUpdate()
    {
        if (Target == null) return;

        Vector3 targetPosition = Target.position + Offset;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            SmoothSpeed * Time.deltaTime
        );
    }
}

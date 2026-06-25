using UnityEngine;

public class CameraTargetFollow : MonoBehaviour
{
    public Transform Player;
    public float Speed;


    void LateUpdate()
    {
        if (Player == null) return;

        Vector3 targetPosition = Player.position;

        targetPosition.z = transform.position.z;

        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            Speed * Time.deltaTime
        );
    }
}

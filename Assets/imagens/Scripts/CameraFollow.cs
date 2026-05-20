using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Transform startPoint;
    public Transform endPoint;

    public float speed = 5f;
    public float offsetX = 5f;

    void LateUpdate()
    {
        if (player == null || startPoint == null || endPoint == null) return;

        // Target horizontal
        float targetX = player.position.x + offsetX;

        // Limita entre StartPoint e EndPoint
        targetX = Mathf.Clamp(targetX, startPoint.position.x, endPoint.position.x);

        // Aplica suavização
        Vector3 targetPosition = new Vector3(targetX, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPosition, speed * Time.deltaTime);
    }
}
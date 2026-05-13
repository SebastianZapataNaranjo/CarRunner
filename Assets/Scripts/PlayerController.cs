using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float laneDistance = 2f;
    private int currentLane = 1; // 0 izquierda, 1 centro, 2 derecha
    public float speed = 10f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A) && currentLane > 0)
            currentLane--;

        if (Input.GetKeyDown(KeyCode.D) && currentLane < 2)
            currentLane++;

        Vector3 targetPosition = new Vector3((currentLane - 1) * laneDistance, 0.5f, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPosition, speed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            GameManager.instance.GameOver(); // llama al GameManager
        }
    }
}
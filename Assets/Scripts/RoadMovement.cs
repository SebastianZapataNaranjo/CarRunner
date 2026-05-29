using UnityEngine;

public class RoadMovement : MonoBehaviour
{
    public float speed = 10f;
    public Transform player;
    public float roadLength = 100f;

    void Update()
    {
        transform.Translate(Vector3.back * speed * Time.deltaTime);

        if (transform.position.z < player.position.z - roadLength)
        {
            transform.position = new Vector3(
                transform.position.x,
                transform.position.y,
                transform.position.z + roadLength * 3f
            );
        }
    }
}
using UnityEngine;

public class RoadMovement : MonoBehaviour
{
    public float speed = 10f;
    public float resetZ = 20f;

    void Update()
    {
        transform.Translate(Vector3.back * speed * Time.deltaTime);

        if (transform.position.z < -10f)
        {
            transform.position = new Vector3(0, 0, resetZ);
        }
    }
}
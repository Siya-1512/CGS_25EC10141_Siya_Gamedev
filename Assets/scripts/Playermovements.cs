using UnityEngine;

public class Playermovement : MonoBehaviour
{
    public float speed = 5f;
    public bool canMove = false;



    void Update()
    {
        if (!canMove)
            return;

        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A))
            horizontal = -1f;

        if (Input.GetKey(KeyCode.D))
            horizontal = 1f;

        if (Input.GetKey(KeyCode.W))
            vertical = 1f;

        if (Input.GetKey(KeyCode.S))
            vertical = -1f;

        Vector3 movement = (transform.right * horizontal + transform.forward * vertical).normalized;

        transform.position += movement * speed * Time.deltaTime;
    }
}



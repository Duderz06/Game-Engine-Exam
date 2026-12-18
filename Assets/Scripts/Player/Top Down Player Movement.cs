using UnityEngine;

public class TopDownPlayerMovement : MonoBehaviour
{

    public float MoveSpeed = 1f;
    private Rigidbody RB;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        RB = GetComponent<Rigidbody>();

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 Movement = new Vector3(0, 0, 0);

        if (Input.GetKey(KeyCode.D))
        {

            Movement.x += MoveSpeed;

        }

        if (Input.GetKey(KeyCode.A))
        {

            Movement.x -= MoveSpeed;

        }

       


        RB.linearVelocity = Movement;
    }
}

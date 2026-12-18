using UnityEngine;

public class EnemyMovementBoss : MonoBehaviour
{

    public bool MoveLeft = true;
    public float MoveDownAmount = 1;
    private float MoveSpeed=0;

    private GameHandler GH;
    private Rigidbody RB;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GH = GameHandler.Instance;

        MoveSpeed = GH.EnemySpeed;
        RB = GetComponent<Rigidbody>();


        SetMovement();
    }

    public void SetMovement() {

        if (MoveLeft)
        {

            RB.linearVelocity = new Vector3(-MoveSpeed, 0, 0);

        }
        else {

            RB.linearVelocity = new Vector3(MoveSpeed, 0, 0);


        }

    }
   

    public void ChangeDir() { 
    
        MoveLeft = !MoveLeft;
        transform.position = new Vector3(transform.position.x, transform.position.y-MoveDownAmount, transform.position.z);


        SetMovement();

    }


}

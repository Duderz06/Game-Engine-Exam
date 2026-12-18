using UnityEngine;

public class PlayerShot : MonoBehaviour
{

    public float Speed = 5f;

    public Rigidbody RB;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }


    private void FixedUpdate()
    {
        if (transform.position.y > 15) { 
        
            gameObject.SetActive(false);
        
        }
    }

    private void OnEnable()
    {
        RB.linearVelocity = new Vector3(0,Speed,0);
    }

    private void OnDisable()
    {
        RB.linearVelocity = Vector3.zero;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy")) {

            Destroy(other.gameObject);
            gameObject.SetActive(false);



        }

        else if (other.gameObject.CompareTag("Wall"))
        {

            gameObject.SetActive(false);



        }
    }

}

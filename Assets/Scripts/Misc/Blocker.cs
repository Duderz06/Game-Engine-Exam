using UnityEngine;

public class Blocker : MonoBehaviour
{

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {

            Destroy(gameObject);



        }

    }

}

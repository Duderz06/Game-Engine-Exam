using UnityEngine;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{

    public GameObject GameOverText;

    public void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {

            Destroy(gameObject);
            GameOverText.SetActive(true);
            Time.timeScale = 0f;

        }

    }


}

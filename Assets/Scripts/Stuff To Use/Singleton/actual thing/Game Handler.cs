using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameHandler : MonoBehaviour
{

    public string SceneName;

    public int Wave = 1;
    public int AmountOfEnemies = 5;
    public int EnemiesToAdd = 2;
    public float EnemySpeed = 1f;
    public float EnemySpeedAdd = 0.25f;

    public static GameHandler Instance { get; private set; }

    public virtual void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }


    public void LevelOver()
    {

        Wave++;
        AmountOfEnemies += EnemiesToAdd;
        EnemySpeed += EnemySpeedAdd;
        SceneManager.LoadScene(SceneName);


    }

    public void UpdateUI(TextMeshProUGUI text) {

        text.text = "Wave = " + Wave;
    
    }



}

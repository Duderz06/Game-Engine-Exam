using UnityEngine;

public class BeatWaveChecker : MonoBehaviour
{
    private Enemy E;

    private int DeadAmount = 0;
    private int AmountOfEnemies;
    private GameHandler GH;


    void Start()
    {


        GH = GameHandler.Instance;

        AmountOfEnemies = GH.AmountOfEnemies;

    }

    private void OnDestroy()
    {
        if (E != null)
        {
            E.Event -= Event;
        }
    }


    private void Event(string a)
    {
        Debug.Log(a);

        DeadAmount++;

        if (DeadAmount >= AmountOfEnemies) {

            GH.LevelOver();


        }



    }


    public void NewEnemy(Enemy a)
    {
        a.Event += Event;
    }

}

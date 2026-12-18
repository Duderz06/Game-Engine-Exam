using EditorAttributes;
using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private GameHandler GH;
    private EnemyFactory EF;

    [Header("transforms")]
    [GUIColor(GUIColor.Blue)]
    public Transform SpawnPoint;
    public Transform EnemyBoss;

    [Line]

    [Header("variables")]
    [GUIColor(GUIColor.Green)]
    public float TimeBetween;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GH = GameHandler.Instance;
        EF = FindAnyObjectByType<EnemyFactory>();

        TimeBetween = GH.TimeBetweenEnemySpawns;

        StartCoroutine(SpawnThings());
    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public IEnumerator SpawnThings() {

        int Spawned = 0;
        while (Spawned < GH.AmountOfEnemies) {

            Spawn(EnemyBoss);
            Spawned++;
        
            yield return new WaitForSeconds(TimeBetween);
        }
    
    
    }




    public void Spawn(Transform Parent)
    {

        if (EF == null || SpawnPoint == null)
        {
            return;
        }

        int Num = Random.Range(0, EF.Prefabs.Count);
        GameObject enemy = EF.Spawn(Num, SpawnPoint.position);

        enemy.transform.parent = Parent;

    }


}

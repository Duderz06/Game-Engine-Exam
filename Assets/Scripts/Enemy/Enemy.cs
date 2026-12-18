using EditorAttributes;
using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{

    private EnemyMovementBoss EMB;



    public event Action<string> Event;

    private BeatWaveChecker BWC;
    
    [Header("death message")]
    [GUIColor(GUIColor.Red)]
    public string String = "I have died";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EMB = FindAnyObjectByType<EnemyMovementBoss>();

        BWC = FindAnyObjectByType<BeatWaveChecker>();

        BWC.NewEnemy(this);

    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if ((EMB.MoveLeft && transform.position.x < -13)||(!EMB.MoveLeft && transform.position.x > 13)) {

            EMB.ChangeDir();
        }

      


    }




    private void OnDestroy()
    {

        Event?.Invoke(String);


    }


   

}

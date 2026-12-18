using UnityEngine;

public class Enemy : MonoBehaviour
{

    private EnemyMovementBoss EMB;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EMB = FindAnyObjectByType<EnemyMovementBoss>();


    }

    // Update is called once per frame
    void FixedUpdate()
    {

        if ((EMB.MoveLeft && transform.position.x < -13)||(!EMB.MoveLeft && transform.position.x > 13)) {

            EMB.ChangeDir();
        }

      


    }



}

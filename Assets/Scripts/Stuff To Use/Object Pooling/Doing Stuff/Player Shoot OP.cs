using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PlayerShootOP : MonoBehaviour
{
    public GameObject Obj;

    public int AmountToSpawn = 10;
    private List<GameObject> ShotPool = new List<GameObject>();

    public int WhichObj = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(SpawnAtStart());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) {




            GameObject Shot = ShotPool[WhichObj];

            Shot.SetActive(true);



            WhichObj++;
            if (WhichObj >= ShotPool.Count)
            {

                WhichObj = 0;

            }

            Shot.transform.position = transform.position;


        }


    }

    public IEnumerator SpawnAtStart()
    {


        yield return null;



        while (ShotPool.Count < AmountToSpawn)
        {
            GameObject a = Instantiate(Obj, transform.position, transform.rotation);



            ShotPool.Add(a);
            a.SetActive(false);

        }


    }



}

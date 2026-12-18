using EditorAttributes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class PlayerShootOP : MonoBehaviour
{


    [Header("prefab")]
    [GUIColor(GUIColor.Green)]
    public GameObject Obj;
    [Line]

    [Header("Pool Stuff")]
    [GUIColor(GUIColor.Blue)]
    public int AmountToSpawn = 10;
    private List<GameObject> ShotPool = new List<GameObject>();

    public int WhichObj = 0;
    [Line]
    [Header("dirty flag thing")]
    [GUIColor(GUIColor.Brown)]
    private bool CanShoot = false;
    public float Cooldown = 0.25f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartCoroutine(SpawnAtStart());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space)&&CanShoot) {




            GameObject Shot = ShotPool[WhichObj];

            Shot.SetActive(true);



            WhichObj++;
            if (WhichObj >= ShotPool.Count)
            {

                WhichObj = 0;

            }

            Shot.transform.position = transform.position;
             StartCoroutine(ShootCooldown());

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

        CanShoot = true;

    }


    public IEnumerator ShootCooldown(){

        CanShoot = false;

        yield return new WaitForSeconds(Cooldown);

        CanShoot=true;
    
    }

}

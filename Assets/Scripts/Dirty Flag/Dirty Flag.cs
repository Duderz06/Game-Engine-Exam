using UnityEngine;

public class DirtyFlag : MonoBehaviour
{

    public bool DoneThing = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        if (!DoneThing) {

            DoneThing = true;
            Debug.Log("Dirty Flag");
        
        }

    }
}

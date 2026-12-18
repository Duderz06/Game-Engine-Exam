using UnityEngine;

public class Observer : MonoBehaviour
{
    private ObserverTeller OT;

    void Start()
    {
        OT = FindAnyObjectByType<ObserverTeller>();

        OT.Event += Event;
    }

    private void OnDestroy()
    {
        if (OT != null)
        {
            OT.Event -= Event;
        }
    }


    private void Event(string a)
    {
        Debug.Log("Observer doing stuff");
        Debug.Log(a);
    }


}
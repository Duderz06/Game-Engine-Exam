using System;
using UnityEngine;

public class ObserverTeller : MonoBehaviour
{

    public string Thing = "adsdaafs";

    public event Action<string> Event;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            NotifyObserver();
        }
    }


    protected void NotifyObserver()
    {
        Event?.Invoke(Thing);
    }



}

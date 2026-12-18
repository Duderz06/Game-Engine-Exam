using TMPro;
using UnityEngine;

public class UIChangeSceneUpdate : MonoBehaviour
{

    public TextMeshProUGUI Text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameHandler.Instance.UpdateUI(Text);

    }

   
}

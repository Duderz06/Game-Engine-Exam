using UnityEngine;
using EditorAttributes;

public class Examples : MonoBehaviour
{
    [Header("colour test")]

    [GUIColor(GUIColor.Green)]
    public float A = 0;
    public int B = 0;
    [GUIColor(GUIColor.Blue)]
    public string C = "";
    public Color colour = Color.white;

    [GUIColor(GUIColor.White)]
    [Header("stuff test")]

    public string fasfafe = "adasda";
    [Line]
    public string asfdsadas = "qwedsa";

    [SerializeField, TagDropdown] private string field;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

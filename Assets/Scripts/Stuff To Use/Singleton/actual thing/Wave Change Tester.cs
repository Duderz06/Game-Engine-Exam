using UnityEngine;

public class WaveChangeTester : MonoBehaviour
{
    private void OnEnable()
    {
        GameHandler.Instance.LevelOver();

    }
}

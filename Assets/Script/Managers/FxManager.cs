using UnityEngine;

public class FxManager : MonoBehaviour
{
    public static FxManager Instance { get; private set; }
    public GameObject[] fxPrefabs;

    private void Start()
    {
        Instance = this;
    }
    private void Update()
    {

    }
}
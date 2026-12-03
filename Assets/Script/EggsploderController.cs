using UnityEngine;

public class EggsploderController : MonoBehaviour
{
    public GameObject egg;

    public GameObject posEgg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnEgg()
    {
        Instantiate(egg, posEgg.transform.position, Quaternion.identity);
    }
}

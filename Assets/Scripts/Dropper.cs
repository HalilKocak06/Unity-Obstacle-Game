using UnityEngine;

public class Drpğğer : MonoBehaviour
{
    float timeToWait = 2f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time > timeToWait)
        {
            Debug.Log("Lookout Below!");
        }
        
    }
}

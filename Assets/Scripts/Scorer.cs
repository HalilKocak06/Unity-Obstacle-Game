using UnityEngine;

public class Scorer : MonoBehaviour
{
    int total_hit = 0;
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag != "Hit")
        {
            total_hit++;
            Debug.Log("You hit total : " + total_hit);
        }
        

    }
}

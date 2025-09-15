using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    int total_hit = 0;
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Player")
        {
            GetComponent<MeshRenderer>().material.color = Color.red;
        }
        gameObject.tag = "Hit";
    }
}

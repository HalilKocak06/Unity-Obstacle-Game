using UnityEngine;

public class ObjectHit : MonoBehaviour
{
    int total_hit = 0;
    private void OnCollisionEnter(Collision other)
    {

        GetComponent<MeshRenderer>().material.color = Color.red;
        Debug.Log("Something hit me !! I AM OBSTACLE");
    }
}

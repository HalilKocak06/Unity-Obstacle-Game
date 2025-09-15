using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] float speed = 0.5f;
    [SerializeField] Transform player;
    Vector3 playerPosition; //oyuncunun pozisyonunu sakladığımız değişken


    void Awake()
    {
        
        gameObject.SetActive(false);

    }
    void Start()
    {
        playerPosition = player.transform.position; //oyun başladığında player'ın konumunu 1 kere alıyoruz ve kayıt ediyoruz .

    }

    void Update()
    {
        MoveToPlayer();
        DestroyWhenReached();
    }

    void MoveToPlayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, playerPosition, Time.deltaTime * speed);
    }

    void DestroyWhenReached()
    {
        if (transform.position == playerPosition)
        {
            Destroy(gameObject); //gameobject bu scriptin bağlı olduğu objedir !!.
        }
    }
}

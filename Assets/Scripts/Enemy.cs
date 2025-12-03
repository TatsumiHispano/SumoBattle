using UnityEngine;

public class Enemy : MonoBehaviour
{
    
    private Rigidbody _rigidbody;
    
    [SerializeField]  private float moveForce = 3f;
    
    private GameObject player;
    
    private SpawnManager spawnManager;
    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();
        player = GameObject.Find("Player");
        spawnManager = GameObject.FindGameObjectWithTag("SpawnManager").GetComponent<SpawnManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (player != null)
        {
        Vector3 direction = (player.transform.position - this.transform.position).normalized;
        _rigidbody.AddForce(moveForce * direction);
        
        }

        if (transform.position.y < -5)
        {
            SumarPuntos();
            Destroy(gameObject);
        }
}

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Muerte") )
        {
            Destroy(this.gameObject);
            spawnManager.decremetarEnemegios();
        }
    }

    void SumarPuntos()
    {
        PlayerController player = GameObject.Find("Player").GetComponent<PlayerController>();

        if (player.hasPowerUp || player.hasKillPowerUp)
        {
            ScoreManager.instance.AddPoints(1);
        }
        else
        {
            ScoreManager.instance.AddPoints(3);
        }

        FindAnyObjectByType<SpawnManager>().decremetarEnemegios();
    }
}

using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    
    [SerializeField] private Rigidbody PlayerRB;
    [SerializeField] private float moveForce = 3f;
    [SerializeField] private float forwardInput;
    public bool hasPowerUp = false ; 
     private GameObject focalPoint;
     public bool hasKillPowerUp = false;
     
     private float powerUpTime = 7f;
     private GameObject powerUpContainer;
   [SerializeField] private GameObject[] powerUpRings;
    private SpawnManager spawnManager;
     
     
     [SerializeField] private float powerUpForce = 50f;
    void Start()
    {
        PlayerRB = this.GetComponent<Rigidbody>();
        spawnManager = FindAnyObjectByType<SpawnManager>();
        focalPoint = GameObject.Find("FocalPoint"); // esto es lo mismo que tener la variable en serieaflied y pasarlo desde el inspector
    }

    // Update is called once per frame
    void Update()
    {
        forwardInput = Input.GetAxis("Vertical");
        PlayerRB.AddForce(moveForce * forwardInput * focalPoint.transform.forward , ForceMode.Force);
        powerUpContainer = GameObject.Find("PowerUpContainer");
        powerUpContainer.transform.position = this.transform.position;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Muerte"))
        {
            Destroy(this.gameObject);
            SceneManager.LoadScene("Prototype 4");
        }

        if (other.CompareTag("PoweUp"))
        {
            hasPowerUp = true;
            Destroy(other.gameObject);
            StartCoroutine(PowerUpCountDown());
        }
        
        if (other.gameObject.CompareTag("Muerte1"))
        {
            hasKillPowerUp = true;  // ← ACTIVAMOS power up de muerte
            // Eliminar todos los enemigos
            GameObject[] enemigos = GameObject.FindGameObjectsWithTag("Enemigo");

            foreach (GameObject enemigo in enemigos)
            {
                ScoreManager.instance.AddPoints(1);
                Destroy(enemigo);
                spawnManager.decremetarEnemegios();
            }

            
            
           

            // Destruir el power-up
            Destroy(other.gameObject);
            
            // apagamos el power up tras un breve momento
            StartCoroutine(KillPowerUpCooldown());
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemigo") && hasPowerUp == true)
        {
            Rigidbody enemyRigibody = collision.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = collision.gameObject.transform.position -  this.transform.position;
            enemyRigibody.AddForce(awayFromPlayer * powerUpForce, ForceMode.Impulse);
        }
    }

    IEnumerator PowerUpCountDown()
    {
        for (int i = 0; i < powerUpRings.Length; i++)
        {
            powerUpRings[i].gameObject.SetActive(true);
            yield return new WaitForSeconds(powerUpTime / powerUpRings.Length);
            powerUpRings[i].gameObject.SetActive(false);
        }
       
        hasPowerUp = false; 
      
    }
    IEnumerator KillPowerUpCooldown()
    {
        yield return new WaitForSeconds(1f);
        hasKillPowerUp = false;
    }
}

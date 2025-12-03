using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform powerUpsParent;
  public GameObject enemy1;
    public GameObject enemy2;
    public GameObject enemy3;

    private float spawnRange = 9f;
    private float spawnPosX, spawnPosZ;

    public GameObject powerUp;   // PowerUp tipo 1
    public GameObject powerUp2;  // PowerUp tipo 2

    public int enemyWave = 1;

    private int enemyCount;

    void Start()
    {
        enemyCount = enemyWave;
        SpawnEnemyWave(enemyWave);
        SpawnRandomPowerUps(); // Genera entre 0 y 2 powerups aleatorios
    }

    private Vector3 GenerateSpawnPosition()
    {
        spawnPosX = Random.Range(-spawnRange, spawnRange);
        spawnPosZ = Random.Range(-spawnRange, spawnRange);
        Vector3 randomPos = new Vector3(spawnPosX, 0, spawnPosZ);
        return randomPos;
    }

    private void Update()
    {
        if (enemyCount == 0)
        {
            enemyWave++;
            enemyCount = enemyWave;
            SpawnEnemyWave(enemyWave);
            SpawnRandomPowerUps(); // En cada oleada se generan de nuevo
        }
    }

    public void decremetarEnemegios()
    {
        enemyCount--;
    }

    private void SpawnEnemyWave(int numberOfEnemies)
    {
        for (int i = 0; i < numberOfEnemies; i++)
        {
            GameObject enemigoAleatorio = ElegirEnemigoAleatorio();
            Instantiate(enemigoAleatorio, GenerateSpawnPosition(), enemigoAleatorio.transform.rotation);
        }
    }

    private GameObject ElegirEnemigoAleatorio()
    {
        int tipo = Random.Range(1, 4); // 1, 2 o 3

        switch (tipo)
        {
            case 1:
                return enemy1;
            case 2:
                return enemy2;
            case 3:
                return enemy3;
            default:
                return enemy1;
        }
    }

    private void SpawnRandomPowerUps()
    {
        int cantidad = Random.Range(0, 3); // genera 0, 1 o 2

        for (int i = 0; i < cantidad; i++)
        {
            // Elegir aleatoriamente entre los dos powerups
            GameObject powerUpElegido = (Random.Range(0, 2) == 0) ? powerUp : powerUp2;

            GameObject nuevoPowerUp =
                Instantiate(powerUpElegido, GenerateSpawnPosition(), powerUpElegido.transform.rotation);

            nuevoPowerUp.transform.SetParent(powerUpsParent);
        }
    }
    
}

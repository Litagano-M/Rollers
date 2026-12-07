using UnityEditor.PackageManager;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject player;
    public GameObject[] enemies;

    private float spawnRadius = 15f;
    private float firstSpawnDelay = 3f;
    private float startingSpawnRateInSeconds = 2f;
    [SerializeField] private float difficultyAdjustedSpawnRate;
    private GameManager gameManager;

    private void Awake()
    {
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    private void Start()
    {
        
    }

    private void OnEnable()
    {
        difficultyAdjustedSpawnRate = startingSpawnRateInSeconds;
        Invoke(nameof(SpawnEnemy), firstSpawnDelay);
    }

    private void Update()
    {
        difficultyAdjustedSpawnRate = startingSpawnRateInSeconds / (1 + Mathf.Floor(gameManager.DifficultyFactor));
    }

    private void SpawnEnemy()
    {
        if (gameManager.gameStarted && !gameManager.gameOver && !gameManager.playerDead)
        {
            Vector3 spawnPos = GenerateRandomSpawnPos();
            int enemyIndex = Random.Range(0, enemies.Length);

            Instantiate(enemies[enemyIndex], spawnPos, enemies[enemyIndex].transform.rotation);
        }

        if (gameManager.gameStarted && !gameManager.gameOver)
        {
            Invoke(nameof(SpawnEnemy), difficultyAdjustedSpawnRate);
        }
    }

    private Vector3 GenerateRandomSpawnPos()
    {
        Vector2 randomDirection = Random.onUnitCircle * spawnRadius;
        Vector3 randomDirectionOnXZPlane = new Vector3(randomDirection.x, 0, randomDirection.y);

        Ray validSpawnPosTestRay = new Ray(player.transform.position, randomDirectionOnXZPlane);

        GameObject[] walls = GameObject.FindGameObjectsWithTag("Wall");
        bool validSpawnPos = false;

        int whileBreak = 0;

        while (!validSpawnPos)
        {
            foreach (GameObject wall in walls)
            {
                validSpawnPos = !wall.GetComponent<Collider>().Raycast(validSpawnPosTestRay, out RaycastHit hitInfo, spawnRadius);

                if (!validSpawnPos)
                {
                    Vector3 reflectedHitPoint = Vector3.Reflect(hitInfo.point - player.transform.position, hitInfo.normal);

                    Debug.DrawLine(player.transform.position, hitInfo.point, Color.red, 0.5f);
                    Debug.DrawLine(hitInfo.point, hitInfo.point + hitInfo.normal, Color.green, 0.5f);
                    Debug.DrawLine(hitInfo.point, hitInfo.point + reflectedHitPoint, Color.cyan, 0.5f);

                    validSpawnPosTestRay.direction = reflectedHitPoint;
                    break;
                }

            }

            whileBreak++;

            if (whileBreak > 10)
            {
                Debug.Log("Spawn point check logic aborted");
                break;
            }
        }

        Debug.DrawLine(player.transform.position, validSpawnPosTestRay.GetPoint(spawnRadius), Color.red, 0.5f);
        return validSpawnPosTestRay.GetPoint(spawnRadius);
    }
}

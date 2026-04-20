using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public Transform spawnPoint;

    void Start()
    {
        InvokeRepeating(nameof(Spawn), 0, 2f);
    }

    void Spawn()
    {
        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            bool isGameOver = player.GetComponent<PlayerController>().gameOver;
            if (isGameOver) return;
        }

        int randomType = Random.Range(0, 3);
        
        GameObject obstacle = ObstacleObjectPool.instance.Acquire(randomType);

        if (obstacle != null)
        {
            obstacle.transform.position = spawnPoint.position;
            obstacle.transform.rotation = spawnPoint.rotation;

            MoveLeft moveLeftScript = obstacle.GetComponent<MoveLeft>();
            if (moveLeftScript != null)
            {
                moveLeftScript.obstacleType = randomType;
            }
        }
    }
}
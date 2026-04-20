using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 10f;
    
    [HideInInspector] public int obstacleType; 

    void Start()
    {
    }

    void Update()
    {
        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            bool isGameOver = player.GetComponent<PlayerController>().gameOver;
            if (isGameOver)
            {
                speed = 0;
            }
        }

        transform.Translate(Vector3.left * speed * Time.deltaTime);

        if (transform.position.x < -15 && gameObject.CompareTag("Obstacle"))
        {
            ObstacleObjectPool.instance.Release(gameObject, obstacleType);
        }
    }
}
using System.Collections.Generic;
using UnityEngine;

public class ObstacleObjectPool : MonoBehaviour
{
    public static ObstacleObjectPool instance;

    public GameObject obstacleBarrelPrefab;
    public GameObject obstacleBarrierPrefab;
    public GameObject obstacleStoneWallPrefab;
    public int poolSize = 10;

    private List<GameObject> obstacleBarrelPool;
    private List<GameObject> obstacleBarrierPool;
    private List<GameObject> obstacleStoneWallPool;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        obstacleBarrelPool = new List<GameObject>();
        obstacleBarrierPool = new List<GameObject>();
        obstacleStoneWallPool = new List<GameObject>();
    }

    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            CreateNewObstacle(0);
            CreateNewObstacle(1);
            CreateNewObstacle(2);
        }
    }

    private void CreateNewObstacle(int type)
    {
        GameObject obj = null;
        if (type == 0) obj = Instantiate(obstacleBarrelPrefab);
        else if (type == 1) obj = Instantiate(obstacleBarrierPrefab);
        else if (type == 2) obj = Instantiate(obstacleStoneWallPrefab);

        if (obj != null)
        {
            obj.SetActive(false);
            if (type == 0) obstacleBarrelPool.Add(obj);
            else if (type == 1) obstacleBarrierPool.Add(obj);
            else if (type == 2) obstacleStoneWallPool.Add(obj);
        }
    }

    public GameObject Acquire(int obstacleType)
    {
        List<GameObject> targetPool = null;

        if (obstacleType == 0) targetPool = obstacleBarrelPool;
        else if (obstacleType == 1) targetPool = obstacleBarrierPool;
        else if (obstacleType == 2) targetPool = obstacleStoneWallPool;

        if (targetPool == null) return null;

        if (targetPool.Count == 0)
        {
            CreateNewObstacle(obstacleType);
        }

        GameObject obstacle = targetPool[0];
        targetPool.RemoveAt(0);
        obstacle.SetActive(true);

        return obstacle;
    }

    public void Release(GameObject obstacle, int obstacleType)
    {
        obstacle.SetActive(false);
        
        if (obstacleType == 0) obstacleBarrelPool.Add(obstacle);
        else if (obstacleType == 1) obstacleBarrierPool.Add(obstacle);
        else if (obstacleType == 2) obstacleStoneWallPool.Add(obstacle);
    }
}
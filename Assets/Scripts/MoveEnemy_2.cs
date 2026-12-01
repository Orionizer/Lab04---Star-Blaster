using System;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;

public class MoveEnemy_2 : MonoBehaviour
{
    EnemySpawner enemySpawner;
    EnemyWaves WaveEnemy;
    Transform[] getPointsWave;
    PlayerController playerController;
    void Start()
    {
        enemySpawner = FindFirstObjectByType<EnemySpawner>();
        playerController = FindFirstObjectByType<PlayerController>();
        WaveEnemy = enemySpawner.GetCurrentWave();
        getPointsWave = WaveEnemy.WavePoints();
        transform.position = getPointsWave[UnityEngine.Random.Range(0,getPointsWave.Length)].position;
    }
    void Update()
    {
        Move();
    }

    void Move()
    {
        Vector3 playerPosition = playerController.transform.position;
        float moveDelta = WaveEnemy.GetEnemyMoveSpeed() * Time.deltaTime;
        Vector2 newPos = new Vector2(playerPosition.x,transform.position.y - 5);
        transform.position = Vector2.MoveTowards(transform.position, newPos, moveDelta);
        if (transform.position.y <= playerPosition.y - 30)
        {
            Destroy(gameObject);
        }
    }
    
}

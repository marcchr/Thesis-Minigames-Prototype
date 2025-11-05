using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] GameObject minigamePanel;
    //public float spawnWaitTime;
    public bool canSpawn = true;
    // Start is called before the first frame update
    void Start()
    {
        //SpawnEnemy();
    }

    private void Awake()
    {
        SpawnEnemy();
    }

    // Update is called once per frame
    void Update()
    {
        if (canSpawn == true)
        {
            canSpawn = false;
            //float elapsedTime = 0;
            //elapsedTime += Time.deltaTime;
            //if (elapsedTime > spawnWaitTime)
            //{
                SpawnEnemy();
            //}
        }
    }

    //public IEnumerator SpawnEnemy()
    //{
    //    while (canSpawn == true)
    //    {
    //        float elapsedTime = 0;
    //        elapsedTime += Time.deltaTime;
    //        if (elapsedTime > spawnWaitTime && canSpawn == true)
    //        {
    //            var enemy = Instantiate(enemyPrefab, minigamePanel.transform);
    //            enemy.GetComponent<EnemyController>().spawner = this;
    //            canSpawn = false;
    //        }
    //    }
    //    yield return null;
    //}

    public void SpawnEnemy()
    {
        var enemy = Instantiate(enemyPrefab, minigamePanel.transform);
        enemy.GetComponent<EnemyController>().spawner = this;
        canSpawn = false;
          
       
    }
}

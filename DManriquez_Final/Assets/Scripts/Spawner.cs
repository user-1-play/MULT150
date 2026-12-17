using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Timers;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject powerupPrefab;
    public GameObject obstaclePrefab;
    public GameObject doughnutPrefab;
    public GameObject oiiaCatPrefab;
    public float spawnCycle = .5f;

    GameManager manager;
    float elapsedTime;
   
    // Start is called before the first frame update
    void Start()
    {
       manager = GetComponent<GameManager>(); 
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        if(elapsedTime > spawnCycle)
        {
            GameObject temp;
            int randomSpawn = Random.Range(0, 100);
            if (randomSpawn < 40)
            {
                temp = Instantiate(powerupPrefab);
            }
            else if(randomSpawn < 80)
                {
                    temp = Instantiate(obstaclePrefab);
                }
            else if(randomSpawn < 90)
                {
                    temp = Instantiate(doughnutPrefab);
                }
            else
                {
                    temp = Instantiate(oiiaCatPrefab);
                    Collidable catMovement = temp.GetComponent<Collidable>();
                    catMovement.moveSpeed = 5f;
                }
    
            UnityEngine.Vector3 position = temp.transform.position;
            position.x = Random.Range(-3f, 3f);
            temp.transform.position = position;

            Collidable col = temp.GetComponent<Collidable>();
            col.manager = manager;

            elapsedTime = 0;
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    private Rigidbody targetRb;
    private GameManager gameManager;
    public ParticleSystem explosionParticle;
    private float minSpeed = 18;
    private float maxSpeed = 24;
    private float maxTorque = 10;
    private float xRange = 12;
    private float ySpawnPos = 20;
    public int pointValue;
    // Start is called before the first frame update
    void Start()
    {
        targetRb = GetComponent<Rigidbody>();
        targetRb.AddForce(RandomForce(), ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque(), RandomTorque(), RandomTorque(), ForceMode.Impulse);
        transform.position = RandomSpawnPos();
        spawnParticle();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    Vector3 RandomForce()
    {
        return Vector3.up * UnityEngine.Random.Range(minSpeed,maxSpeed);
    }
    float RandomTorque()
    {
     return UnityEngine.Random.Range(-maxTorque,maxTorque);
    }
    Vector3 RandomSpawnPos()
    {
        return new Vector3(UnityEngine.Random.Range(-xRange,xRange) ,ySpawnPos);
    }

    void spawnParticle()
    {
    Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if(gameManager.isGameActive)
        {
        Destroy(gameObject);
        Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);
        gameManager.UpdateScore(pointValue);
        }
        if (gameObject.CompareTag("Bad"))
        {
            gameManager.GameOver();
        }
    }
}


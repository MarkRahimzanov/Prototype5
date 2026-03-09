using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    private Rigidbody targetRb;
    private float minSpeed = 12;
    private float maxSpeed = 16;
    private float maxTorque = 10;
    private float xRange = 4;
    private float ySpawnPos = -6;
    public int pointValue;

    private GameManager gameManager;
    public ParticleSystem exploisionParticle;
    void Start()
    {
        targetRb = GetComponent<Rigidbody>();
        targetRb.AddForce(RandomForce(),ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque() , RandomTorque() ,RandomTorque(), ForceMode.Impulse);
        transform.position = RandomSpawnPos();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        Debug.Log(gameManager);
    }
    Vector3 RandomForce(){
        return Vector3.up * Random.Range(minSpeed, maxSpeed);
    }
    float RandomTorque(){
        return Random.Range(-maxTorque, maxTorque);
    }
    Vector3 RandomSpawnPos(){
        return new Vector3 (Random.Range(-xRange,xRange), ySpawnPos);
    }
    private void OnMouseDown(){
        if(gameManager.isGameActive){
            Destroy(gameObject);
            Instantiate(exploisionParticle, transform.position,exploisionParticle.transform.rotation);
            gameManager.UpdateScore(pointValue);
        }
        
    }
    private void OnTriggerEnter(Collider other){
        if(!gameObject.CompareTag("Bad")){
            gameManager.GameOver();
        }
        gameManager.GameOver();
        Destroy(gameObject);
    }
}

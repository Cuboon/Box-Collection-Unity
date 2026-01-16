using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController2 : MonoBehaviour
{
    // Start is called before the first frame update
     public float horizontalInput;
 public float speed = 20.0f;
  public float xRange = 20;
  public GameObject Projectile;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
if (transform.position.x < -xRange)
{
    transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
}
if (transform.position.x > xRange)
{
    transform.position =  new Vector3(xRange, transform.position.y, transform.position.z);
}
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.forward * horizontalInput * Time.deltaTime *speed);
    }
}

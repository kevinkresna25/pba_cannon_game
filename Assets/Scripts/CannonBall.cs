using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannonBall : MonoBehaviour
{
    public float Speed = 20f;
    public float Lifetime = 5f;

    // Start is called before the first frame update
    void Start()
    {
        // Berikan Kecepatan Awal
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.velocity = transform.up * Speed;

        // Destroy
        Destroy(gameObject, Lifetime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

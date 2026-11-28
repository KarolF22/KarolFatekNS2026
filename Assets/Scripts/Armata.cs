using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Armata : MonoBehaviour
{
    
    [SerializeField] private GameObject Bullet;

    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 10;
    [SerializeField] private float rotateSpeed = 5;

    [SerializeField] private float maxForce = 50;
    [SerializeField] private float force = 1;
    [SerializeField] private float loadSpeed = 5;

    [SerializeField] private Gradient gradient;
    [SerializeField] private SpriteRenderer fill;

    private void Update()
    {
        transform.Rotate(0, 0, -rotateSpeed * Time.deltaTime * Input.GetAxis("Horizontal"));


        if (Input.GetKey(KeyCode.Space))
        {
            if (force < maxForce)
            {
                force += Time.deltaTime * loadSpeed;
            }
        }

        fill.color = gradient.Evaluate(force / maxForce);
        
        if (Input.GetKeyUp(KeyCode.Space))
        {
            GameObject createdBullet = Instantiate(Bullet, firePoint.position, firePoint.rotation, null);
            Rigidbody2D createdRB = createdBullet.GetComponent<Rigidbody2D>();
            createdRB.AddForce(firePoint.up.normalized * (bulletSpeed * force), ForceMode2D.Impulse);
            
            force = 1;
        }
    }
}

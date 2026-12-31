using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretController : MonoBehaviour
{
      [SerializeField] private Transform Head;
      [SerializeField] private float turnSpeed = 5f;
      [SerializeField] private GameObject Bullet;
      [SerializeField] private float bulletSpeed = 1000f;
      [SerializeField] private Transform FirePoint;
      [SerializeField] private float delayBetweenShots;
      
      [SerializeField] private LayerMask _detectedLayer;

      private Transform _player;
      private bool _shouldShoot;
      private bool _fire;
      private float _fireRange;

      private void Awake()
      {
            CircleCollider2D circle = GetComponent<CircleCollider2D>();
            Vector3 scale = circle.transform.lossyScale;
            _fireRange = circle.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y));
      }

      private void FixedUpdate()
      {
            if(!_player) return;
            Vector2 dir = _player.position - Head.position;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            Quaternion newRotation = Quaternion.Euler(0f, 0f, angle - 180f);
            Head.rotation = Quaternion.RotateTowards(Head.rotation, newRotation, turnSpeed * Time.fixedDeltaTime);

            if (_shouldShoot && !_fire)
            {
                  RaycastHit2D hit = Physics2D.Raycast(Head.position, dir, _fireRange, _detectedLayer);
                  if (!hit.collider) return;
                  
                  if (hit.collider.CompareTag("Player"))
                  {
                        StartCoroutine(ShootingWithFireRate());
                  }
            }
      }

      private void OnTriggerEnter2D(Collider2D other)
      {
            if (other.CompareTag("Player"))
            {
                  _player = other.transform;
                  _shouldShoot = true;
            }
      }

      private void OnTriggerExit2D(Collider2D other)
      {
            if (other.CompareTag("Player"))
            {
                  _shouldShoot = false;
            }
      }

      private void Shoot()
      {
           GameObject bulletObj = Instantiate(Bullet, FirePoint.position, Head.rotation);
           bulletObj.GetComponent<Rigidbody2D>().AddForce(-1* FirePoint.right * bulletSpeed);
      }

      private IEnumerator ShootingWithFireRate()
      {
            _fire = true;
            Shoot();
            yield return new WaitForSeconds(delayBetweenShots);
            _fire = false;
      }
}

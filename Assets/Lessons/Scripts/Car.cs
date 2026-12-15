using System;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
   public float driveSpeed = 1000f;
   public float steerSpeed = 40f;

   public List<Wheel> wheels;
   public Transform centerOfMass;

   private Rigidbody rb;

   private void Awake()
   {
      rb = GetComponent<Rigidbody>();
   }

   private void FixedUpdate()
   {
      float inputY = Input.GetAxis("Vertical") * driveSpeed;
      float inputX = Input.GetAxis("Horizontal") * steerSpeed;

      foreach (Wheel wheel in wheels)
      {
         wheel.collider.motorTorque = inputY;

         if (wheel.canSteer)
         {
            wheel.collider.steerAngle = inputX;
         }
      }

      rb.centerOfMass = centerOfMass.localPosition;
   }
}

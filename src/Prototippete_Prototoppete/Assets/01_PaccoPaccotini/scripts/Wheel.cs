using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace PaccoPaccotini
{
    [Serializable]
    public class Wheel
    {
        [FormerlySerializedAs("WheelPosition")] public Transform WheelTransform;
        public LayerMask LayerMask;
        
        [FormerlySerializedAs("SuspensionRestDistance")] [Header("SPRING FORCE DATA")]
        public float RestLength = 0.2f;
        public float SpringTravel = 0.5f;

        private float _minLength;
        private float _maxLength;
        private float _springLength;
        
        public float SpringStrength = 100f;
        public float SpringDamping = 10f;
        public float Radius = 0.3f;
        
        [Header("STEER FORCE DATA")]
        public bool CanSteer = true;
        public float WheelMass = 10f;
        public float Grip = 0.2f;
        public float MaxSteerAngle = 30f;
        public float SteerSpeed = 10f;
        public float SteerFactor = 10f;



        private Vector3 _suspensionForce;
        private float _currentSteerAngle = 0f;

        public void Init()
        {
            _minLength = RestLength - SpringTravel;
            _maxLength = RestLength + SpringTravel;
            _springLength = RestLength;
        }


        public float GetMaxLength() => _maxLength;
        public bool CheckOnGround(out RaycastHit hit)
        {
            return Physics.Raycast(WheelTransform.position, -WheelTransform.up, out hit, _maxLength + Radius , LayerMask);
        }
        
        public void ApplySpringForce(Rigidbody carRigidBody , RaycastHit hit)
        {

      
            float lastLength = _springLength;
            
            _springLength = hit.distance - Radius;
            _springLength = Mathf.Clamp(_springLength, _minLength, _maxLength);
            
            float springVelocity = (lastLength - _springLength) / Time.fixedDeltaTime;
            float dampForce = SpringDamping * springVelocity;
            float springForce = SpringStrength * (RestLength - _springLength);
            
            _suspensionForce = (springForce + dampForce) * WheelTransform.up;
            
            carRigidBody.AddForceAtPosition(_suspensionForce , hit.point);
            
        }

        
        public void ApplySteering(Rigidbody carRigidBody , float steeringInput , float speedFactor)
        {
            _currentSteerAngle = Mathf.Lerp(_currentSteerAngle, steeringInput * MaxSteerAngle, SteerSpeed * Time.fixedDeltaTime);
            WheelTransform.localRotation = Quaternion.Euler(Vector3.up * _currentSteerAngle);

            if (Physics.Raycast(WheelTransform.position, -WheelTransform.up, out RaycastHit hit, _maxLength + Radius))
            {
                Vector3 steerDirection = WheelTransform.right;
                
                float steerForce = _currentSteerAngle * SteerFactor * speedFactor;
                
                carRigidBody.AddForceAtPosition(steerDirection * steerForce, hit.point , ForceMode.Force);
            }
        }

        public void ApplyAccelerationForce(Rigidbody carRigidBody , float speed)
        {


            if (Physics.Raycast(WheelTransform.position, -WheelTransform.up, out RaycastHit hit, _maxLength + Radius))
            {
                Vector3 forwardWheel = WheelTransform.forward;
                
                float carSpeed = Vector3.Dot(carRigidBody.transform.forward ,carRigidBody.linearVelocity) * speed;


                Vector3 tractionForce = forwardWheel * speed;
                carRigidBody.AddForceAtPosition(tractionForce, hit.point, ForceMode.Force);
            }
         
        }
    }
}
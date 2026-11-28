using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace PaccoPaccotini
{
    [RequireComponent(typeof(Rigidbody))]
    public class CarController : MonoBehaviour
    {
        
        [SerializeField] private float _maxSpeed = 30f;
        [SerializeField] private float _accelerationRate = 10f;
        [SerializeField] private float _brakeForce = 100f;
        
        [Header("STEERING DATA")]
        [SerializeField] private float _steerForce = 10f;
        [Range(0 , 1)]
        [SerializeField] private float _carGrip = 0.9f;
        [SerializeField] private float _steeringSensitivity = 100f;
        [SerializeField] private float _turnSensitivity = 0.05f; 

        [Header("WHEELS DATA")]
        [SerializeField] private Wheel[] _wheels;
        
        
        private Rigidbody _rb;
        private float _steerDirection = 0;
        private float _accelerationInput = 0f;
        private float _currentSpeed = 0f;
        private Vector3 _currentVelocity = Vector3.zero;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            foreach (Wheel wheel in _wheels)
            {
                wheel.Init();
            }
        }
        

        
        
        public void GetPlayerSteeringDirection(InputAction.CallbackContext ctx) => _steerDirection = ctx.ReadValue<Vector2>().x;
        public void GetPlayerAccelerationInput(InputAction.CallbackContext ctx) => _accelerationInput = ctx.ReadValue<Vector2>().y;

        private void FixedUpdate()
        {
            if (_accelerationInput > 0.1f)
            {
                _currentSpeed += _accelerationRate * Time.fixedDeltaTime;
                _currentSpeed = Mathf.Min(_currentSpeed, _maxSpeed);
            }
            else if (_accelerationInput < -0.1f)
            {
                if (_currentSpeed > 0.1f)
                    _currentSpeed -= _brakeForce * Time.fixedDeltaTime;
                else
                    _currentSpeed -= _accelerationRate * 0.2f * Time.fixedDeltaTime;
                _currentSpeed = Mathf.Max(_currentSpeed, -_maxSpeed);
            }
            else
            {
                _currentSpeed = Mathf.MoveTowards(_currentSpeed, 0, _accelerationRate * 100 * Time.fixedDeltaTime);
            }

            foreach (var wheel in _wheels)
            {
                if (wheel.CheckOnGround(out RaycastHit hit))
                    wheel.ApplySpringForce(_rb, hit);
                // if (wheel.CanSteer)
                // {
                //     wheel.ApplySteering(_rb, _steerDirection , speedFactor);
                //     wheel.ApplyAccelerationForce(_rb , _currentSpeed);
                // } 
            }

            Vector3 carForward = transform.forward;

            if (_rb.linearVelocity.magnitude < _maxSpeed || _currentSpeed < 0f)
            {
                
                _rb.AddForce(carForward * ( _currentSpeed));
            }

            float speedFactor = Mathf.Clamp01(_rb.linearVelocity.magnitude / _maxSpeed);
            
            _rb.AddForce(transform.right * (_steerDirection * _steerForce * speedFactor));
            
            
            
            if (_rb.linearVelocity.magnitude > 0.1f)
            {
                float currentForwardVel = Vector3.Dot(_rb.linearVelocity, carForward);
                float currentRightVel = Vector3.Dot(_rb.linearVelocity, transform.right);
                
                currentRightVel *= (1.0f - _carGrip);

                
                Vector3 newVelocity = (carForward * currentForwardVel) + (transform.right * currentRightVel);
            
                
                _rb.linearVelocity = newVelocity;
            }
            
            float turnAmount = _steerDirection * Time.fixedDeltaTime * _steeringSensitivity; 
            transform.Rotate(0, turnAmount * _rb.linearVelocity.magnitude * _turnSensitivity, 0);
            
        }


        private void OnDrawGizmos()
        {
            
            foreach (var wheel in _wheels)
            {
                Ray ray = new Ray(wheel.WheelTransform.position, -wheel.WheelTransform.up * (wheel.GetMaxLength() + wheel.Radius));
                Gizmos.color = Color.blue;
                Ray forwardRay = new Ray(wheel.WheelTransform.position, wheel.WheelTransform.forward);
                Gizmos.DrawRay(forwardRay);
                Gizmos.color = Color.pink;
                Ray rightRay = new Ray(wheel.WheelTransform.position, wheel.WheelTransform.right);
                Gizmos.DrawRay(rightRay);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    Gizmos.color = Color.red;
                    Gizmos.DrawRay(wheel.WheelTransform.position, wheel.WheelTransform.up * (wheel.RestLength - hit.distance));
                }
                else
                {
                    Gizmos.color = Color.green;
                    Gizmos.DrawRay(ray);
                }
            }
        }
    }
}
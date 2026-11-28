using System;
using UnityEngine;

namespace PaccoPaccotini
{
    [RequireComponent(typeof(Rigidbody))]
    public class EntityPhysics : MonoBehaviour
    {
        [SerializeField] private float _groundCheckDistance = 1.5f;
        [SerializeField] private float _groundDistance = 1f;
        [SerializeField] private float _snapForce = 50f;
        [SerializeField] private float _dampForce = 10f;
        [SerializeField] private ForceMode _forceMode = ForceMode.Force;
        private Rigidbody _rb;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            RaycastHit hit;

            if (Physics.Raycast(transform.position, Vector3.down, out hit, _groundDistance))
            {
                float currentDistance = hit.distance;
                float offset = _groundDistance - currentDistance;

                if (Mathf.Abs(offset) > 0.001f)
                {
                    float force = offset * _snapForce - _rb.linearVelocity.y * _dampForce;
                    _rb.AddForce(hit.normal * force, _forceMode);
                }
            }
            
        }

        public void AddForce(Vector3 force, ForceMode forceMode = ForceMode.Force)
        {
            _rb.AddForce(force, forceMode);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(transform.position, 0.3f);
            Gizmos.color = Color.green;
            
            Ray ray = new Ray(transform.position, Vector3.down);
            Gizmos.DrawRay(transform.position , Vector3.down * _groundCheckDistance);
            if (Physics.Raycast(ray, out var hit , _groundCheckDistance ))
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(hit.point, 0.3f);
                Gizmos.color = Color.blue;
                Gizmos.DrawRay(hit.point, hit.normal * _groundCheckDistance);
            }
            
        }
    }
}
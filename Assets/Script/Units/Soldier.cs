using System;
using UnityEngine;

namespace BattleSin.Unit
{
    public class Soldier : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _rotationspeed = 10f;
        [SerializeField] private float _stoppingDistance = 0.1f;
        [SerializeField] private float _maxDrift = 1f;
        [SerializeField] private float _cohesionStrength = 1f;

        private Unit _parentUnit;
        private Vector3 _formationOffsetPosition;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            if(_parentUnit == null) return;

            Vector3 targetPos = _parentUnit.GetWorldPositionInUnit(_formationOffsetPosition);
            Vector3 toTarget = targetPos - transform.position;

            if(toTarget.magnitude > _maxDrift)
            {
                targetPos = transform.position + toTarget.normalized * _maxDrift;
            }

            Vector3 move = toTarget * _cohesionStrength;
            transform.position += move * Time.deltaTime;
            
            Vector3 direction = targetPos - transform.position;

            if(direction.magnitude > _stoppingDistance)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, _rotationspeed * Time.deltaTime);
            }
        }

        public void Initialise(Unit unit, Vector3 offset)
        {
            _formationOffsetPosition = offset;
            _parentUnit = unit;
            transform.position = _parentUnit.GetWorldPositionInUnit(_formationOffsetPosition);
        }
    }
}
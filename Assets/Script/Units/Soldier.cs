using System;
using UnityEngine;

namespace BattleSin.Unit
{
    public class Soldier : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 5f;
        [SerializeField] private float _rotationspeed = 10f;
        [SerializeField] private float _stoppingDistance = 0.1f;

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

            transform.position = Vector3.Lerp(transform.position, targetPos, _moveSpeed * Time.deltaTime);
            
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
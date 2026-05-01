using System;
using System.Collections.Generic;
using UnityEngine;


namespace BattleSin.Unit
{

    public class Unit : MonoBehaviour
    {
        public UnitData unitData;

        private List<Soldier> _formationList = new List<Soldier>();

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            CreateFormation();
        }

        // Update is called once per frame
        void Update()
        {

        
        
        }

        public Vector3 GetWorldPositionInUnit(Vector3 offsetPosition)
        {
            Vector3 pos = transform.position + transform.rotation * offsetPosition;
            pos.y = Terrain.activeTerrain.SampleHeight(pos);
            return pos;
        }

        private void CreateFormation()
        {
            var rows = unitData.DefaultRows;
            var cols = unitData.DefaultColumns;
            var spacing = unitData.DefaultSpacing;

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    Vector3 offset = new Vector3(
                        (c - cols / 2f) * spacing,
                        0,
                        -r * spacing);

                    var obj = Instantiate(unitData.SoldierPrefab, transform.position, Quaternion.identity);
                    var soldier = obj.GetComponent<Soldier>();
                    soldier.Initialise(this, offset);

                    _formationList.Add(soldier);
                }
            }
        }
    }
}
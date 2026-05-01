using UnityEngine;

namespace BattleSin.Unit
{
    [CreateAssetMenu(fileName = "UnitData", menuName = "Battle Sim/UnitData")]
    public class UnitData : ScriptableObject
    {
        public string UnitName;
        public GameObject SoldierPrefab;
        public int DefaultRows;
        public int DefaultColumns;
        public float DefaultSpacing;
    }
}
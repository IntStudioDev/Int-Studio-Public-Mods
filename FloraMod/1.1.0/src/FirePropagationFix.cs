using UnityEngine;

namespace FloraMod
{
    [SkipSerialisation]
    public class FirePropagationFix : MonoBehaviour
    {
        public void Awake()
        {
            var firePropagationMap = GetComponent<LocalFirePropagationMap>();
            firePropagationMap.Collider = GetComponent<Collider2D>();
            firePropagationMap.CalculationOffset = new Vector2(-0.05f, 0);
            firePropagationMap.SendMessage("CalculatePoints");
            firePropagationMap.SendMessage("MergeByDistance");
            firePropagationMap.SendMessage("CalculateNeighbours");
        }
    }
}

using UnityEngine;

namespace FloraMod
{
    [SkipSerialisation]
    public class TreeBehaviour : MonoBehaviour
    {
        void Awake()
        {
            var colliders = GetComponentsInChildren<Collider2D>();
            foreach (var col0 in colliders)
                foreach (var col1 in colliders)
                    if (col0 != col1)
                        IgnoreCollisionStackController.RequestIgnoreCollision(col0, col1);
        }
    }
}

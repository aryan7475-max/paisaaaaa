using UnityEngine;

namespace Game.Enemies
{
    public class CoverSystem : MonoBehaviour
    {
        public bool IsInCover(Vector3 position, out Vector3 coverPoint)
        {
            // Simple implementation: check if there is cover nearby
            coverPoint = Vector3.zero;
            RaycastHit hit;
            if (Physics.Raycast(position, Vector3.forward, out hit, 5f))
            {
                if (hit.collider.CompareTag("Cover"))
                {
                    coverPoint = hit.point;
                    return true;
                }
            }
            return false;
        }
    }
}

using System.Collections.Generic;
using UnityEngine;

namespace Game.Enemies
{
    public class SquadManager : MonoBehaviour
    {
        private List<EnemyAI> _members = new List<EnemyAI>();

        public void RegisterMember(EnemyAI member)
        {
            _members.Add(member);
        }

        public void UnregisterMember(EnemyAI member)
        {
            _members.Remove(member);
        }

        public void AlertAll(Vector3 targetPosition)
        {
            foreach (var member in _members)
            {
                member.SetAlertTarget(targetPosition);
            }
        }
    }
}

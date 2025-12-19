using Game.Movement;
using UnityEngine;

namespace Game.Movement
{
    public class PlayerMovementValidator : IMovementValidator
    {
        public bool CanMove(Vector3 oldPos, Vector3 newPos)
        {
            Vector3 deltaPos = newPos - oldPos;
            return deltaPos.magnitude >= 1f;
        }
    }
}
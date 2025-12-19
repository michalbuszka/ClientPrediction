using Game.Movement;
using UnityEngine;

namespace Game.Networking.Server.ServerMovement
{
    public class PlayerMovementValidator : IMovementValidator
    {
        public bool CanMove(Vector3 oldPos, Vector3 newPos)
        {
            Vector3 deltaPos = newPos - oldPos;
            return deltaPos.magnitude <= 1.0f;
        }
    }
}
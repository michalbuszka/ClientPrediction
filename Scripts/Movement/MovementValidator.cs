using UnityEngine;

namespace Game.Movement
{
    public interface IMovementValidator
    {
        public bool CanMove(Vector3 oldPos, Vector3 newPos);
    }
}
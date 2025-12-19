using UnityEngine;

namespace Game.Movement
{
    public class PlayerMovement : Movement, IMovement
    {
        public PlayerMovement (GameObject gameObject) : base(gameObject)
        {
             movementValidator = new PlayerMovementValidator(); 
        }
        public void SetPos(Vector3 pos)
        {
            if (movementValidator.CanMove(gameObject.transform.position, pos))
                gameObject.transform.position = pos;
        }
        public void SetRotation(Vector3 rotation)
        {
            gameObject.transform.rotation = Quaternion.Euler(rotation);
        }
    }

}
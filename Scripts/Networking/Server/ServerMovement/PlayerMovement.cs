using Game.Movement;
using UnityEngine;

namespace Game.Networking.Server.ServerMovement
{
    public class PlayerMovement : ServerMovemement, IServerMovement
    {
        public PlayerMovement(GameObject gameObject) : base(gameObject)
        {

        }
        public IMovementValidator movementValidator = new PlayerMovementValidator();
        public void SetPos(string packet)
        {
            var updatePos = JsonUtility.FromJson<PacketFactory.UpdatePos>(packet);
            Vector3 newPos = new Vector3(updatePos.posX, updatePos.posY, updatePos.posZ);
            if (movementValidator.CanMove(this.gameObject.transform.position, newPos))
                this.gameObject.transform.position = newPos;
        }

        public void SetRotation(string packet)
        {
            var updateRotation = JsonUtility.FromJson<PacketFactory.UpdateRotation>(packet);
            Vector3 newRotation = new Vector3(updateRotation.rotationX, updateRotation.rotationY, updateRotation.rotationZ);
            this.gameObject.transform.rotation = Quaternion.Euler(newRotation);
        }
    }

}
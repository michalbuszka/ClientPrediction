using Game.Movement;
using UnityEngine;

namespace Game.Networking.Client
{
    public static class PacketFactory
    {
        public class UpdatePos : Game.Networking.Packets.UpdatePos, ICreatablePacket <IMovement>
        {
            public UpdatePos() 
            {
                this.subtype = "UpdatePlayerPos";
            }
            public string Prepare(IMovement movement)
            {
                posX = movement.GetPos().x;
                posY = movement.GetPos().y;
                posZ = movement.GetPos().z;
                return GetString(this);
            }
        }
        public class UpdateRotation : Game.Networking.Packets.UpdateRotation, ICreatablePacket<IMovement>
        {
            public UpdateRotation() 
            {
                this.subtype = "UpdatePlayerRotation";
            }
            public string Prepare(IMovement movement)
            {
                rotationX = movement.GetRotation().x;
                rotationY = movement.GetRotation().y;
                rotationZ = movement.GetRotation().z;
                return GetString(this);
            }
        }
        public class UpdatePosAndRotation : Game.Networking.Packets.UpdatePosAndRotation, ICreatablePacket<IMovement>
        {
            public UpdatePosAndRotation()
            {
                this.subtype = "UpdatePlayerPosAndRotation";
            }
            public string Prepare(IMovement movement)
            {
                posX = movement.GetPos().x;
                posY = movement.GetPos().y;
                posZ = movement.GetPos().z;
                rotationX = movement.GetRotation().x;
                rotationY = movement.GetRotation().y;;
                rotationZ = movement.GetRotation().z;
                return GetString(this);
            }
        }

        public class LocalPlayerHash : Packet
        {
            public int hash;
        }
    }
}
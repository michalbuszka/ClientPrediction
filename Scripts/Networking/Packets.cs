using UnityEngine;

namespace Game.Networking
{
    public class Packets
    {
        public class SpawnPlayer : Packet
        {
            public int hash;
            public float posX;
            public float posY;
            public float posZ;
            public float rotationX;
            public float rotationY;
            public float rotationZ;
            public string prefabName;
            public string nick;
            public int health;
        }
        public class UpdatePos : MovementPacket
        {
            public int hash;
            public float posX;
            public float posY;
            public float posZ;
        }
        public class UpdateRotation : MovementPacket
        {
            public int hash;
            public float rotationX;
            public float rotationY;
            public float rotationZ;
        }
        public class UpdatePosAndRotation : MovementPacket
        {
            public int hash;
            public float posX;
            public float posY;
            public float posZ;
            public float rotationX;
            public float rotationY;
            public float rotationZ;
        }
        public class LocalPlayerHash : Packet
        {
            public int hash;
        }
    }
}
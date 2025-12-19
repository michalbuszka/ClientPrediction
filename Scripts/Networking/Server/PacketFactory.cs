using UnityEngine;
namespace Game.Networking.Server
{
    public static class PacketFactory
    {
        public class SpawnPlayer : Game.Networking.Packets.SpawnPlayer, ICreatablePacket<INPlayer>
        {
            public SpawnPlayer() 
            {
                this.type = "SpawnPlayer";
            }
            public string Prepare(INPlayer arg)
            {
                hash = arg.GetHashCode();
                nick = arg.GetNick();
                posX = arg.GetPos().x;
                posY = arg.GetPos().y;
                posZ = arg.GetPos().z;
                return GetString(this);
            }
        }
        public class UpdatePos : Game.Networking.Packets.UpdatePos, ICreatablePacket <IObject>
        {
            public string Prepare(IObject arg)
            {
                hash = arg.GetHashCode();
                posX = arg.GetPos().x;
                posY = arg.GetPos().y;
                posZ = arg.GetPos().z;
                return GetString(this);
            }
        }
        public class UpdateRotation : Game.Networking.Packets.UpdateRotation, ICreatablePacket<IObject>
        {
            public string Prepare(IObject arg)
            {
                hash = arg.GetHashCode();
                rotationX = arg.GetRotation().x;
                rotationY = arg.GetRotation().y;
                rotationZ = arg.GetRotation().z;
                return GetString(this);
            }
        }
        public class LocalPlayerHash : Game.Networking.Packets.LocalPlayerHash, ICreatablePacket<NPlayer>
        {
            public LocalPlayerHash () 
            {
                this.type = "LocalPlayerHash";
            }

            public string Prepare(NPlayer arg)
            {
                LocalPlayerHash packet = new LocalPlayerHash();
                hash = arg.GetHashCode();
                return GetString(this);
            }
        }
        public class UpdatePlayerPos : UpdatePos
        {
            public UpdatePlayerPos()
            {
                this.subtype = "UpdatePlayerPos";
            }
        }
        public class UpdatePlayerRotation : UpdateRotation
        {
            public UpdatePlayerRotation()
            {
                this.subtype = "UpdatePlayerRotation";
            }
        }
        public class UpdatePlayerPosAndRotation : Game.Networking.Packets.UpdatePosAndRotation
        {
            public UpdatePlayerPosAndRotation()
            {
                this.subtype = "UpdatePlayerPosAndRotation";
            }
            public string Prepare(INPlayer nPlayer)
            {
                LocalPlayerHash packet = new LocalPlayerHash();
                hash = nPlayer.GetHash();
                posX = nPlayer.GetPos().x;
                posY = nPlayer.GetPos().y;
                posZ = nPlayer.GetPos().z;
                rotationX = nPlayer.GetRotation().x;
                rotationY = nPlayer.GetRotation().y;
                rotationZ = nPlayer.GetRotation().z;
                return GetString(this);
            }
        }
    }
}

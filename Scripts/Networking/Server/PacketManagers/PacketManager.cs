using UnityEngine;

namespace Game.Networking.Server.PacketManagers
{
    public class PacketManager 
    {
        MovementManager movementManager;
        public PacketManager ()
        {
            movementManager = new MovementManager ();   
        }
        public void ManagePackets ()
        {
            foreach (NPlayer player in NetworkMenager.Instance.Players)
            {
                foreach (string packet in player.Host.Packets)
                {
                    try
                    {
                        Packet packetType = JsonUtility.FromJson<Packet>(packet);
                        switch (packetType.type)
                        {
                            case "Movement":
                                movementManager.Manage(player, packet, packetType.subtype); 
                                break;
                        }
                    }
                    catch
                    {
                        
                    }
                    player.Host.RemovePacket(packet);
                }
            }
        }
    }
}

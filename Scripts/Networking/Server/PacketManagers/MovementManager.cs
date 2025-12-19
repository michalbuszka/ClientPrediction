using System.Net.Sockets;
using UnityEngine;

namespace Game.Networking.Server.PacketManagers
{
    public class MovementManager 
    {
        public void Manage (NPlayer player, string packet, string packetSubtype)
        {
            switch (packetSubtype)
            {
                case "UpdatePlayerPos":
                    player.Movement.SetPos(packet);
                    break;
                case "UpdatePlayerRotation":
                    player.Movement.SetRotation(packet);
                    break;
            }
        }
    }
}
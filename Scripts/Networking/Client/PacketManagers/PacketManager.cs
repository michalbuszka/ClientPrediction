

using System;
using UnityEngine;

namespace Game.Networking.Client.PacketManagers
{
    class PacketManager
    {
        private SpawnManager spawnManager;
        private MovementManager movementManager;
        public PacketManager() 
        {
            spawnManager = new ();
            movementManager = new();
        }
        public void ManagePackets()
        {
            foreach (string packet in NetworkMenager.Instance.Packets)
            {
                try
                {
                    Packet packetType = JsonUtility.FromJson<Packet>(packet);
                    switch (packetType.type)
                    {
                        case "LocalPlayerHash":
                            spawnManager.SpawnLocalPlayer(packet);
                            break;
                        case "SpawnPlayer":
                            spawnManager.SpawnPlayer(packet);
                            break;
                        case "Movement":
                            movementManager.Manage(packet, packetType.subtype);
                            break;
                    }
                }
                catch (Exception e) 
                {
                    Debug.Log(e);
                }
                NetworkMenager.Instance.RemovePacket(packet);
            }
        }
    }

}
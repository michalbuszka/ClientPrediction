using UnityEngine;
using Game.Networking.Server.PacketManagers;

namespace Game.Networking.Server
{
    public class Server : MonoBehaviour
    {
        private PacketManager packetManager;
        private DataSynchronizer dataSynchronizer;
        private void ServerOperations()
        {
            packetManager.ManagePackets();
            dataSynchronizer.Synchronize();
        }
        public void Init()
        {
            NetworkMenager.Instance.Init();
            packetManager = new();
            dataSynchronizer = new();
        }
        public void ReceiveData ()
        {
            NetworkMenager.Instance.ReceiveData();
        }
        private void Start()
        {
            if (Game.Settings.Instance.Mode == Game.Settings.NetworkMode.Server)
            {
                Init();
                InvokeRepeating("ReceiveData", 0, 1.0f / Game.Networking.Settings.tickrate);
                InvokeRepeating("ServerOperations", 0, 1.0f / Game.Networking.Settings.tickrate);
            }
        }
    }

}
using UnityEngine;
using Game.Networking.Client.PacketManagers;


namespace Game.Networking.Client
{
    public class Client : MonoBehaviour
    {
        private PacketManager packetManager;
        private void ReceiveData ()
        {
            NetworkMenager.Instance.ReceiveData();
        }
        private void Start()
        {
            if (Game.Settings.Instance.Mode == Game.Settings.NetworkMode.Client)
            {
                NetworkMenager.Instance.Connect();
                packetManager = new();
                InvokeRepeating("ClientOperations", 0, 1.0f / Game.Networking.Settings.tickrate);
                InvokeRepeating("ReceiveData", 0, 1.0f / Game.Networking.Settings.tickrate);
            }
        }
        public void ClientOperations()
        {
            packetManager.ManagePackets();
        }
    }
}

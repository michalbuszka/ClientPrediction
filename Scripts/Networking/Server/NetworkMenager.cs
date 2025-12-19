using System.Collections.Generic;
using System.Net.Sockets;
using System.Net;
using System.IO;
using System.Text;
using System;
using UnityEngine;

namespace Game.Networking.Server
{
    public class NetworkMenager 
    {
        private NetworkMenager ()
        {

        }
        public UdpClient UdpServer;
        private List<NPlayer> players { get; set; } = new List<NPlayer>();
        private static NetworkMenager instance;
        public static NetworkMenager Instance
        {
            get
            {
                if (instance == null)
                    instance = new NetworkMenager();
                return instance;
            }
        }
        public NPlayer[] Players
        {
            get
            {
                lock (players)
                {
                    return players.ToArray();
                }
            }
        }
        private void AddPlayer(NPlayer nPlayer)
        {
            lock (players)
            {
                players.Add(nPlayer);
            }
        }
        private void ManagePacket2Client (IPEndPoint ipEndPoint, string packet)
        {
            foreach (NPlayer nPlayer in Players)
            {
                if (nPlayer.Host.ClientKey == $"{ipEndPoint.Address}:{ipEndPoint.Port}")
                {
                    nPlayer.Host.AddPacket(packet);
                    return;
                }
            }
            NPlayer newPlayer = new NPlayer(ipEndPoint);
            AddPlayer(newPlayer);
            newPlayer.Spawn();
        }
        public void Init ()
        {
            UdpServer = new UdpClient(Settings.port);
        }
        public void ReceiveData()
        {
            while (UdpServer.Available > 0)
            {
                IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, Settings.port);
                try
                {
                    byte[] receivedBytes = UdpServer.Receive(ref remoteEndPoint);
                    string packets = Encoding.UTF8.GetString(receivedBytes);
                    if (packets.IndexOf(Settings.eom) > -1)
                    {
                        string[] data = packets.Split(Settings.eom, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string packet in data)
                        {
                            ManagePacket2Client(remoteEndPoint, packet);
                        }
                    }
                }
                catch (Exception e)
                {
                    
                }
            }
        }
        public void SendBroadcast(string data)
        {
            foreach (NPlayer player in Players)
            {
                player.Host.Send(data);
            }
        }
    }
}

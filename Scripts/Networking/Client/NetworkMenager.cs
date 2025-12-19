using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System;
using System.Net;
using System.IO;
using UnityEngine;

namespace Game.Networking.Client
{
    public class NetworkMenager 
    {
        #nullable enable
        private static NetworkMenager? instance;
        #nullable disable
        private List<string> packets;
        public UdpClient UdpClient { get; private set; }
        private IPEndPoint IPEndPoint;
        public string[] Packets { 
            get 
            {
                lock (packets)
                {
                    return packets.ToArray();
                }
            }
        }
        public static NetworkMenager Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new NetworkMenager();
                }
                return instance;
            }
            set
            {

            }
        }
        private NetworkMenager()
        {
            packets = new List<string>();
        }
        public void Connect()
        {
            UdpClient = new UdpClient();
            UdpClient.Connect(Settings.ip, Settings.port);
            Send("SPAWN");
        }
        public void Send(string data)
        {
            var messageBytes = Encoding.UTF8.GetBytes($"{data}{Settings.eom}");
            UdpClient.Send(messageBytes, messageBytes.Length);
        }
        public void ReceiveData()
        {
            IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, Settings.port);
            while (UdpClient.Available > 0)
            {
                var received = UdpClient.Receive(ref remoteEndPoint);
                string dataString = Encoding.UTF8.GetString(received, 0, received.Length);
                if (dataString.IndexOf(Settings.eom) > -1)
                {
                    string[] data = dataString.Split(Settings.eom, StringSplitOptions.RemoveEmptyEntries);
                    lock (packets)
                    {
                        foreach (string s in data)
                        {
                            packets.Add(s);
                        }
                    }
                }
            }
        }
        public void RemovePacket (string packet)
        {
            lock (packets) 
            {
                if (packets.Contains(packet))
                {
                    packets.Remove(packet);
                }
            }
        }
    }
}


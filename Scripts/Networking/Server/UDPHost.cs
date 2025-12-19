using NUnit.Framework;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Game.Networking.Server
{
    public interface IHost
    {
        public string[] Packets { get; }
        public void RemovePacket(string packet);
        public void Send(string data);
    }
    public class UDPHost : IHost
    {
        private List<string> packets = new List<string>();
        public IPEndPoint RemoteEndPoint {  get; private set; } 
        public string ClientKey { get; set; }
        public UDPHost (IPEndPoint remoteEndPoint)
        {
            this.RemoteEndPoint = remoteEndPoint;
            this.ClientKey = $"{remoteEndPoint.Address}:{remoteEndPoint.Port}";
        }
        public string[] Packets
        {
            get
            {
                lock (packets)
                {
                    return packets.ToArray();
                }
            }
        }
        public void RemovePacket(string packet)
        {
            lock (packets)
            {
                if (packets.Contains(packet))
                    packets.Remove(packet);
            }
        }
        public void Send(string data)
        {
            var echoBytes = Encoding.UTF8.GetBytes(data);
            try
            {
                NetworkMenager.Instance.UdpServer.Send(echoBytes, echoBytes.Length, RemoteEndPoint);
            }
            catch
            {

            }
        }
        public void AddPacket(string packet)
        {
            lock (packets)
            {
                packets.Add(packet);
            }
        }
    }
}
using System.Text;
using UnityEngine;

namespace Game.Networking.Server
{
    public class DataSynchronizer
    {
        public void Synchronize()
        {
            SynchronizePlayers();
        }
        private void SynchronizePlayers ()
        {
            foreach (INPlayer player in NetworkMenager.Instance.Players)
            {
                SynchronizePlayersPosAndRotation(player);
            }
        }
        public static void SynchronizePlayersPos(INPlayer player) 
        {
            string packet = new PacketFactory.UpdatePlayerPos().Prepare(player);
            NetworkMenager.Instance.SendBroadcast(packet);
        }
        public static void SynchronizePlayersRotation(INPlayer player)
        {
            string packet = new PacketFactory.UpdatePlayerRotation().Prepare(player);
            NetworkMenager.Instance.SendBroadcast(packet);
        }
        public static void SpawnOtherPlayersForPlayer(NPlayer player)
        {
            StringBuilder packets = new StringBuilder();
            foreach (NPlayer p in NetworkMenager.Instance.Players)
            {
                if (p != player)
                {
                    packets.Append(new PacketFactory.SpawnPlayer().Prepare(p));
                }
            }
            player.Host.Send(packets.ToString());
        }
        public static void SpawnPlayer (INPlayer player)
        {
            NetworkMenager.Instance.SendBroadcast(new PacketFactory.SpawnPlayer().Prepare(player));
        }
        public static void SendLocalPlayerHash(NPlayer nPlayer)
        {
            string packet = new PacketFactory.LocalPlayerHash().Prepare(nPlayer);
            nPlayer.Host.Send(packet);
        }
        public static void SynchronizePlayersPosAndRotation(INPlayer player) 
        {
            string packet = new PacketFactory.UpdatePlayerPosAndRotation().Prepare(player);
            NetworkMenager.Instance.SendBroadcast(packet);
        }
    }
}
using UnityEngine;
using Game.Networking;
using System.Net;
using Game.Networking.Server.ServerMovement;

namespace Game.Networking.Server
{
    public interface INPlayer : IObject
    {
        public string GetNick();
    };

    public class NPlayer : INPlayer
    {
        private Team team = Team.None;
        public IServerMovement Movement;
        private string Nick { get; set; } = "Embix";
        private GameObject gameObject;
        private Player PlayerScript;
        private GameObject playerPrefab;
        public UDPHost Host;
        public NPlayer (IPEndPoint ipEndPoint)
        {
            this.playerPrefab = Resources.Load("Prefabs/Players/PlayerPrefab") as GameObject;
            this.Host = new UDPHost(ipEndPoint);
            DataSynchronizer.SendLocalPlayerHash(this);
        }
        public void Spawn ()
        {
            this.gameObject = SpawnManager.Instance.Spawn(this.playerPrefab);
            this.Movement = new PlayerMovement(this.gameObject);
            this.PlayerScript = gameObject.GetComponent<Player>();
            DataSynchronizer.SpawnPlayer(this);
            DataSynchronizer.SpawnOtherPlayersForPlayer(this);
        }

        public int GetHash()
        {
            return GetHashCode();
        }

        public string GetNick()
        {
            return Nick;
        }

        public Vector3 GetPos()
        {
            return this.PlayerScript.gameObject.transform.position;
        }

        public Vector3 GetRotation()
        {
            return this.PlayerScript.gameObject.transform.eulerAngles;
        }
    }
}

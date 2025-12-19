using UnityEngine;
using Game.Movement;

namespace Game.Networking.Client.PacketManagers
{
    class SpawnManager
    {
        public void SpawnLocalPlayer(string packet)
        {
            PacketFactory.LocalPlayerHash localPlayerHash = JsonUtility.FromJson<PacketFactory.LocalPlayerHash>(packet);
            GameObject spawnPlayerPrefab = Resources.Load("Prefabs/Players/LocalPlayer") as GameObject;
            GameObject playerGameObject = Game.SpawnManager.Instance.Spawn(spawnPlayerPrefab);
            PlayerList.Instance.localPlayer = playerGameObject.GetComponent<LocalPlayer.LocalPlayer>();
            PlayerList.Instance.localPlayer.ClientHash = localPlayerHash.hash;
        }
        public void SpawnPlayer(string packet)
        {
            if (PlayerList.Instance.localPlayer == null)
                return;
            Game.Networking.Packets.SpawnPlayer spawnPlayer = JsonUtility.FromJson<Game.Networking.Packets.SpawnPlayer>(packet);
            GameObject spawnPlayerPrefab = Resources.Load("Prefabs/Players/PlayerPrefab") as GameObject;
            GameObject playerGameObject = Game.SpawnManager.Instance.Spawn(spawnPlayerPrefab);
            Vector3 spawnPlayerPos = new Vector3(spawnPlayer.posX, spawnPlayer.posY, spawnPlayer.posZ);
            Player playerScript = playerGameObject.GetComponent<Player>();
            playerScript.Hash = spawnPlayer.hash;
            playerScript.Movement = new PlayerMovement(playerGameObject);
            playerScript.Movement.SetPos(spawnPlayerPos);
            PlayerList.Instance.Players.Add(spawnPlayer.hash, playerScript);
            PlayerList.Instance.localPlayer.CheckLocalPlayer(playerScript);
        }
    }
}
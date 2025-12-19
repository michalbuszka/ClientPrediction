using System;
using UnityEngine;
using Game.Movement;
using Unity.VisualScripting;

namespace Game.Networking.Client.PacketManagers
{
    public class MovementManager 
    {
        public void Manage (string packet, string packetSubtype)
        {
            if (PlayerList.Instance.localPlayer == null)
                return;
            switch (packetSubtype)
            {
                case "UpdatePlayerPosAndRotation":
                    PacketFactory.UpdatePosAndRotation updatePosAndRotation = JsonUtility.FromJson<PacketFactory.UpdatePosAndRotation>(packet);
                    SetPosAndRotation(updatePosAndRotation, PlayerList.Instance.Players[updatePosAndRotation.hash].Movement);
                    break;
                case "UpdatePlayerPos":
                    PacketFactory.UpdatePos updatePos = JsonUtility.FromJson<PacketFactory.UpdatePos>(packet);
                    SetPos(updatePos, PlayerList.Instance.Players[updatePos.hash].Movement);
                    break;
                case "UpdatePlayerRotation":
                    PacketFactory.UpdateRotation updateRotation = JsonUtility.FromJson<PacketFactory.UpdateRotation>(packet);
                    SetRotation(updateRotation, PlayerList.Instance.Players[updateRotation.hash].Movement);
                    break;
            }
        }
        private void SetPos(PacketFactory.UpdatePos updatePos, IMovement movement)
        {
            Vector3 pos = new Vector3(updatePos.posX, updatePos.posY, updatePos.posZ);
            movement.SetPos(pos);
        }
        private void SetRotation(PacketFactory.UpdateRotation updateRotation, IMovement movement)
        {
            Vector3 rotation = new Vector3(updateRotation.rotationX, updateRotation.rotationY, updateRotation.rotationZ);
            movement.SetRotation(rotation);
        }
        private void SetPosAndRotation (PacketFactory.UpdatePosAndRotation updatePosAndRotation, IMovement movement)
        {
            Vector3 pos = new Vector3(updatePosAndRotation.posX, updatePosAndRotation.posY, updatePosAndRotation.posZ);
            Vector3 rotation = new Vector3(updatePosAndRotation.rotationX, updatePosAndRotation.rotationY, updatePosAndRotation.rotationZ);
            movement.SetPos(pos);
            movement.SetRotation(rotation);
        }
    }

}
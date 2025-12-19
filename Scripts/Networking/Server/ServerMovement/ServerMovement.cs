using UnityEngine;

namespace Game.Networking.Server.ServerMovement
{
    public interface IServerMovement
    {
        void SetPos(string packet);
        void SetRotation(string packet);
    }
    public class ServerMovemement 
    {
        protected GameObject gameObject;
        public ServerMovemement (GameObject gameObject)
        {
            this.gameObject = gameObject;
        }
    }
}
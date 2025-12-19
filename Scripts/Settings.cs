using UnityEngine;

namespace Game
{
    public class Settings
    {
        public enum NetworkMode : int
        {
            Client = 0,
            Server = 1,
        }
        public NetworkMode Mode { get; set; } = NetworkMode.Server;
        private static Settings instance;
        public static Settings Instance
        {
            get
            {
                if (instance == null)
                    instance = new Settings();
                return instance;
            }
        }
    }

}
using System.Collections.Generic;

namespace Game.Networking.Client
{
    public class PlayerList
    {
        public LocalPlayer.LocalPlayer localPlayer;
        private static PlayerList instance;
        public static PlayerList Instance
        {
            get
            {
                if (instance == null)
                    instance = new PlayerList();
                return instance;
            }
        }
        public Dictionary<int, Player> Players = new Dictionary<int, Player>();
    }
}
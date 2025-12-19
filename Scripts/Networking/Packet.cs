using UnityEngine;

namespace Game.Networking
{
    public interface ICreatablePacket<ArgClass>
    {
        public string Prepare(ArgClass arg);
        public string GetString(object obj);
    }
    public class Packet
    {
        public string type;
        public string subtype;
        public string GetString (object obj)
        {
            return JsonUtility.ToJson(obj) + Settings.eom;
        }
    }
    public class MovementPacket : Packet
    {
        public MovementPacket()
        {
            type = "Movement";
        }
    }
}

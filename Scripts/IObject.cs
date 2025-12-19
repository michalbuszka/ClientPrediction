using UnityEngine;

namespace Game
{
    public interface IObject
    {
        Vector3 GetPos();
        Vector3 GetRotation();
        int GetHash();
    }
}
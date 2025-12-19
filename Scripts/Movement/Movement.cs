using System;
using UnityEngine;

namespace Game.Movement
{
    public interface IMovement 
    {
        public void SetPos (Vector3 pos);   
        public void SetRotation (Vector3 rotation);
        public Vector3 GetPos();
        public Vector3 GetRotation();
    }
    public abstract class Movement
    {
        public GameObject gameObject;
        protected IMovementValidator movementValidator;
        public Movement (GameObject gameObject)
        {
            this.gameObject = gameObject;   
        }
        public Vector3 GetPos()
        {
            return gameObject.transform.position;
        }

        public Vector3 GetRotation()
        {
            return gameObject.transform.rotation.eulerAngles;
        }
    }

}


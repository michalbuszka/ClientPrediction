using Game.Networking.Client;
using Unity.VisualScripting;
using Game.Movement;
using UnityEngine;

namespace Game
{
    public enum Team : int
    {
        None = 0,
        First = 1,
        Second = 2,
    }
    public interface IPlayer 
    {
        public string Nick { get; set; }
    }

    public class Player : MonoBehaviour, IPlayer
    {
        public int Hash { get; set; }
        public string Nick { get; set; }
        public IMovement Movement;
        public Animator animator;
        public void Start ()
        {
            animator = GetComponent<Animator>();    
        }
    }
}
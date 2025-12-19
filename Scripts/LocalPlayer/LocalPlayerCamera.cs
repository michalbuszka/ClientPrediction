using UnityEngine;

namespace Game.LocalPlayer
{
    public class LocalPlayerCamera : MonoBehaviour
    {
        private LocalPlayer localPlayer;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            localPlayer = transform.parent.GetComponent<LocalPlayer>();
        }
        private void FollowPlayer ()
        {
            transform.position = localPlayer.Player.Movement.GetPos();
        }
        // Update is called once per frame
        void Update()
        {
            if (localPlayer.Player == null)
                return;
            if (localPlayer.ViewMode == LocalPlayer.Mode.ControllerMode)
            {
                FollowPlayer();
            }
        }
    }
}

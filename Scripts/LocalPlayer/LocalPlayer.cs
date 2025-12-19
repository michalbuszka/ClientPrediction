using UnityEngine;
using Game.Networking.Client;
using Game;
namespace Game.LocalPlayer
{
    public class LocalPlayer : MonoBehaviour
    {
        public enum Mode : int
        {
            ControllerMode = 0,
            BaseMode = 1,
        }
        private Mode mode = Mode.ControllerMode;
        public Mode ViewMode { get { return mode; } }
        private Camera camera;
        private GameObject baseCameraGameObject, playerCameraGameObject;
        public int ClientHash { get; set; }
        //private float velocity = 1f;
        public Player Player;
        private bool isMoving;
        private float movementProgress = 0;
        private float walkRange = 5;
        private Vector3 movementDirection = Vector3.zero;
        private float Velocity = 8.0f;
        public void Move(float deltaX)
        {
            AnimatorStateInfo stateInfo = Player.animator.GetCurrentAnimatorStateInfo(0);
            if (stateInfo.IsName("Stop"))
            {
                Player.animator.Play("Walk");
            }
            Player.transform.position -= movementDirection * deltaX;
            string packet = new PacketFactory.UpdatePos().Prepare(Player.Movement);
            NetworkMenager.Instance.Send(packet);
        }
        public void SwitchViewMode()
        {
            if (ViewMode == Mode.ControllerMode)
            {
                mode = Mode.BaseMode;
                baseCameraGameObject.SetActive(true);
                playerCameraGameObject.SetActive(false);
            }
            else
            {
                mode = Mode.ControllerMode;
                playerCameraGameObject.SetActive(true);
                baseCameraGameObject.SetActive(false);
            }
        }
        public void SetRotation(Vector3 deltaPos)
        {
            float angle = -1 * Mathf.Atan2(deltaPos.z, deltaPos.x) * 180 / Mathf.PI;
            Player.transform.rotation = Quaternion.Euler(0, angle, 0);
            string packet = new PacketFactory.UpdateRotation().Prepare(Player.Movement);
            NetworkMenager.Instance.Send(packet);
        }
        private Vector3 GetClick2WorldDeltaPos()
        {
            float distance = 0;
            Vector3 worldPos = new Vector3();
            Plane plane = new Plane(Vector3.up, 0);
            Ray ray = camera.ScreenPointToRay(Input.mousePosition);
            if (plane.Raycast(ray, out distance))
            {
                worldPos = ray.GetPoint(distance);
            }
            Vector3 deltaPos = Player.Movement.GetPos() - worldPos;
            deltaPos.y = 0;
            return deltaPos;
        }
        private void movement()
        {
            if (Player == null)
                return;
            if (Input.GetMouseButton(1) && !isMoving)
            {
                movementDirection = GetClick2WorldDeltaPos().normalized;
                movementProgress = 0;
                SetRotation(movementDirection);
                isMoving = true;
            }
            if (walkRange - movementProgress <= 0)
            {
                isMoving = false;
                return;
            }
            if (isMoving)
            {
                movementProgress += Velocity * Time.deltaTime;
                Move(Velocity * Time.deltaTime);
            }
        }
        void Start()
        {
            baseCameraGameObject = GameObject.Find("BaseCamera");
            playerCameraGameObject = GameObject.Find("Camera");
            camera = playerCameraGameObject.GetComponent<Camera>();
            playerCameraGameObject.SetActive(true);
            baseCameraGameObject.SetActive(false);
        }
        public void CheckLocalPlayer(Player player)
        {
            if (Player != null)
                return;
            if (player.Hash == ClientHash)
                AttachPlayer(player);
        }
        private void AttachPlayer(Player player)
        {
            this.Player = player;
        }
        // Update is called once per frame
        void Update()
        {
            if (ViewMode == Mode.ControllerMode)
            {
                movement();
            }
        }
    }
}

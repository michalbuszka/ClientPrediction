using UnityEngine;

namespace Game
{
    public class SpawnManager : MonoBehaviour
    {
        private static SpawnManager instance;
        public static SpawnManager Instance
        {
            get
            {
                return instance;
            }
        }
        public GameObject Spawn(GameObject prefab)
        {
            if (instance != null)
            {
                return Instantiate(prefab);
            }
            return null;
        }
        private void Start()
        {
            instance = this;
        }
    }
}

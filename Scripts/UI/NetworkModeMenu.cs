using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkModeMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void SetNetworkModeServer ()
    {
        Game.Settings.Instance.Mode = Game.Settings.NetworkMode.Server;
        SceneManager.LoadScene("Game");
    }
    public void SetNetworkModeClient()
    {
        Game.Settings.Instance.Mode = Game.Settings.NetworkMode.Client;
        SceneManager.LoadScene("Game");
    }
}

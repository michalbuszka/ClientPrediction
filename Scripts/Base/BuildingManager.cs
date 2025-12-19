using Game.LocalPlayer;
using Game.Networking.Client;
using Game.Networking;
using UnityEngine;

public class BuildingManager : MonoBehaviour
{
    private Camera camera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void PlaceBuilding ()
    {
        float distance = 0;
        Vector3 worldPos = new Vector3();
        Plane plane = new Plane(Vector3.up, 0);
        Ray ray = camera.ScreenPointToRay(Input.mousePosition);
        if (plane.Raycast(ray, out distance))
        {
            worldPos = ray.GetPoint(distance);
        }
        GameObject buildingPrefab = Resources.Load("Prefabs/Buildings/ArmorFactory") as GameObject;
        GameObject buildingGameObject = Instantiate(buildingPrefab); 
        buildingGameObject.transform.position = worldPos;   
    }
    void Start()
    {
        camera = gameObject.GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            PlaceBuilding ();
        }
    }
}

using UnityEngine;

public class ClickManager : MonoBehaviour
{
    public TruckController truck;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Building building = hit.collider.GetComponentInParent<Building>();

                if (building != null)
                {
                    Debug.Log("Clicked building: " + building.name);

                    // 🔥 Direct collect (new system)
                    truck.SendMessage("CollectFromBuilding", SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }
}
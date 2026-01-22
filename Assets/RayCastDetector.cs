using UnityEngine;

public class RayCastDetector : MonoBehaviour
{

    public float maxDistance;

    void Start()
    {
        maxDistance = 8f;  
    }

    // Update is called once per frame
    void Update()
    {

        Ray ray = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f));

        RaycastHit hit;

        Debug.DrawRay(ray.origin, ray.direction * maxDistance, Color.red);

        if (Physics.Raycast(ray, out hit, maxDistance)){

            


            if (hit.collider.CompareTag("Door"))
            {
                UIController.uiActive = true;
                UIController.actionText = "Open the Door";
                UIController.commandText = "Open";
            }
            else
            {
                UIController.uiActive = false;
                UIController.actionText = "";
                UIController.commandText = "";
            }

        }
        else
        {
            UIController.uiActive = false;
        }
        
    }
}

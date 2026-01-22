using System.Security;
using UnityEditor;
using UnityEngine;

public class UIController : MonoBehaviour
{

    public static string actionText;
    public static string commandText;
    public static bool uiActive;
    [SerializeField] GameObject actionObject;   // Serialized field displays the variable in the inspector, even if it is private.
    [SerializeField] GameObject commandObject;  // Good practice to use (here not so necessary, public bhi chalta).
    [SerializeField] GameObject interactiveCross;
    // Update is called once per frame
    void Update()
    {
        if (uiActive)
        {
            actionObject.SetActive(true);
            commandObject.SetActive(true);
            interactiveCross.SetActive(true);

            actionObject.GetComponent<TMPro.TMP_Text>().text = actionText;
            commandObject.GetComponent<TMPro.TMP_Text>().text = "[E]" + commandText;
        }
        else
        {
            actionObject.SetActive(false);
            commandObject.SetActive(false);
            interactiveCross.SetActive(false);
        }
        
    }
}

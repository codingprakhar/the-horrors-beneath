using UnityEngine;

public class BoxScareScript : MonoBehaviour
{

    public GameObject baseBox;

    void Start()
    {
        baseBox.SetActive(true);
        
    }
        
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            baseBox.SetActive(false);

        }
        
    }
}

using UnityEngine;

public class Activator : MonoBehaviour
{
    public GameObject[] firstGroup;
    public GameObject[] SecondGroup;
    public Activator button;
    public Material normal;
    public Material trannsparent;


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cube") || other.CompareTag("Player"))
        {
            foreach (GameObject first in firstGroup)
            {
                first.GetComponent<Renderer>().material = normal;
                first.GetComponent<Collider>().isTrigger = false;
            }
            foreach (GameObject second in SecondGroup)
            {
                second.GetComponent<Renderer>().material = trannsparent;
                second.GetComponent<Collider>().isTrigger = true;
            }
            GetComponent<Renderer>().material = trannsparent;
            button.GetComponent<Renderer>().material = normal;
        }
    }
}

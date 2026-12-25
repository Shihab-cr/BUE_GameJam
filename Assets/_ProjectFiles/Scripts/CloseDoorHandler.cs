using EasyDoorSystem;
using UnityEngine;

public class CloseDoorHandler : MonoBehaviour
{
    [SerializeField] private EasyDoor easyDoorScript;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if(easyDoorScript != null)
            {
            easyDoorScript.automaticPlayerDetection = false;
            easyDoorScript.CloseDoor();

            }
        }
    }
}

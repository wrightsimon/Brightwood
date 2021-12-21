using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    private bool isOpen;
    private GameObject player;
    private GameObject child;
    
    private void Start()
    {
        child = this.transform.GetChild(0).gameObject;
        player = GameObject.FindWithTag("Player");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Open();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Close();
    }

    void Open()
    {
        if (!isOpen) {
            isOpen = true;
            Vector3 openVector = new Vector3();
            openVector.Set(0, 90, 0);
            child.transform.localEulerAngles = openVector;
            FindObjectOfType<AudioManager>().Play("DoorOpen");
        }
    }

    void Close()
    {
        if (isOpen) {
            isOpen = false;
            Vector3 closeVector = new Vector3();
            closeVector.Set(0, 0, 0);
            child.transform.localEulerAngles = closeVector;
            FindObjectOfType<AudioManager>().Play("DoorClose");
        }
    }
}

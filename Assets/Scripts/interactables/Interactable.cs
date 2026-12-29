using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Interactable : MonoBehaviour
{
    //parent class for interactable objects
    
    public GameObject canvas;

    void Awake()
    {
        canvas.SetActive(false);
    }

    void Start()
    {
        PhaseManager.main.Event_Interact.AddListener(Interact);
    }

    void Reset()
    {
        if (canvas == null)
        {
            canvas = this.gameObject.transform.GetChild(0).gameObject;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canvas.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            canvas.SetActive(false);
        }
    }

    void Interact()
    {
        if (canvas.activeInHierarchy)
        {
            Behavior();
        }
    }

    public virtual void Behavior()
    {
        //specified in child classes
        Debug.Log("Interactable parent call");
    }
}

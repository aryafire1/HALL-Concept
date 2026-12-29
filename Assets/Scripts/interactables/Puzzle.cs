using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Puzzle : Interactable
{
    public Material doneIndication;
    
    public override void Behavior()
    {
        this.gameObject.GetComponent<Renderer>().material = doneIndication;
    }
}

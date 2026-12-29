using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartGame : Interactable
{
    public override void Behavior()
    {
        PhaseManager.main.Event_Onslaught?.Invoke();
    }
}

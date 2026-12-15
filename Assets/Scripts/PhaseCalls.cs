using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhaseCalls : MonoBehaviour
{
    // using this for temporary button testing

    public void Onslaught()
    {
        PhaseManager.main.Event_Onslaught?.Invoke();
        Debug.Log("Onslaught triggered");
    }

    public void Fight()
    {
        PhaseManager.main.Event_Fight?.Invoke();
        Debug.Log("Fight triggered");
    }

    public void Chase()
    {
        PhaseManager.main.Event_Chase?.Invoke();
        Debug.Log("Chase triggered");
    }

    public void Puzzle()
    {
        PhaseManager.main.Event_Puzzle?.Invoke();
        Debug.Log("Puzzle triggered");
    }

    public void Transition()
    {
        PhaseManager.main.Event_Transition?.Invoke();
        Debug.Log("Transition triggered");
    }

    public void LastStand()
    {
        PhaseManager.main.Event_LastStand?.Invoke();
        Debug.Log("Last stand triggered");
    }

    public void Loop()
    {
        PhaseManager.main.Event_Loop?.Invoke();
        Debug.Log("Loop triggered");
    }
}

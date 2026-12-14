using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PhaseManager : MonoBehaviour
{
    [HideInInspector] public UnityEvent Event_Onslaught, Event_Fight, Event_Chase, Event_Puzzle, Event_Transition, Event_LastStand, Event_Loop;
    public bool puzzleDone;

    void Awake()
    {
        Event_Onslaught = new UnityEvent();
        Event_Fight = new UnityEvent();
        Event_Chase = new UnityEvent();
        Event_Puzzle = new UnityEvent();
        Event_Transition = new UnityEvent();
        Event_LastStand = new UnityEvent();
        Event_Loop = new UnityEvent();

        puzzleDone = false;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }
}

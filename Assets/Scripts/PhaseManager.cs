using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PhaseManager : MonoBehaviour
{
    public enum Phases {Onslaught, Fight, Chase, Puzzle, Transition, LastStand, Loop}
    [HideInInspector] public UnityEvent Event_Onslaught, Event_Fight, Event_Chase, Event_Puzzle, Event_Transition, Event_LastStand, Event_Loop;
    // Used for player interaction events
    [HideInInspector] public UnityEvent Event_Interact;
    public bool puzzleDone;

    [HideInInspector] public GameObject player;

    //singleton
    public static PhaseManager main;
    void Awake()
    {
        Event_Onslaught = new UnityEvent();
        Event_Fight = new UnityEvent();
        Event_Chase = new UnityEvent();
        Event_Puzzle = new UnityEvent();
        Event_Transition = new UnityEvent();
        Event_LastStand = new UnityEvent();
        Event_Loop = new UnityEvent();
        Event_Interact = new UnityEvent();

        puzzleDone = false;

        if (main == null)
        {
            main = this;
        }

        player = GameObject.FindGameObjectWithTag("Player");
    }
}

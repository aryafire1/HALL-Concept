using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PhaseHandler : MonoBehaviour
{
    // use manager enum phrases to refer to wanted object in phase list
    public GameObject[] phaseObjects;

    [Header("Phase Timing")]
    public float onslaughtTime;
    public float fightTime, chaseTime, puzzleTime, transitionTime, standTime, loopTime;

    [Header("Phase Locations")]
    public Vector2 onslaughtPosition;
    public Vector2 fightPosition, chasePosition, puzzlePosition, transitionPosition, standPosition, loopPosition;

    void Start()
    {
        PhaseManager.main.Event_Onslaught.AddListener(Onslaught);
        PhaseManager.main.Event_Fight.AddListener(Fight);
        PhaseManager.main.Event_Chase.AddListener(Chase);
        PhaseManager.main.Event_Puzzle.AddListener(Puzzle);
        PhaseManager.main.Event_Transition.AddListener(Transition);
        PhaseManager.main.Event_LastStand.AddListener(LastStand);
        PhaseManager.main.Event_Loop.AddListener(Loop);

    }

    void HideAll()
    {
        foreach (GameObject phase in phaseObjects)
        {
            phase.SetActive(false);
        }
    }

    #region Event Callbacks

    void Onslaught()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Onslaught].SetActive(true);
        PhaseManager.main.player.transform.position = onslaughtPosition;
        StartCoroutine(PhaseTiming(onslaughtTime, PhaseManager.main.Event_Fight));
    }
    void Fight()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Fight].SetActive(true);
        PhaseManager.main.player.transform.position = fightPosition;
        StartCoroutine(PhaseTiming(fightTime, PhaseManager.main.Event_Chase));
    }
    void Chase()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Chase].SetActive(true);
        PhaseManager.main.player.transform.position = chasePosition;
        StartCoroutine(PhaseTiming(chaseTime, PhaseManager.main.Event_Puzzle));
    }
    void Puzzle()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Puzzle].SetActive(true);
        PhaseManager.main.player.transform.position = puzzlePosition;
        StartCoroutine(PhaseTiming(puzzleTime, PhaseManager.main.Event_Transition));
    }
    void Transition()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Transition].SetActive(true);
        PhaseManager.main.player.transform.position = transitionPosition;
        StartCoroutine(PhaseTiming(transitionTime, PhaseManager.main.Event_LastStand));
    }
    void LastStand()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.LastStand].SetActive(true);
        PhaseManager.main.player.transform.position = standPosition;
        StartCoroutine(PhaseTiming(standTime, PhaseManager.main.Event_Loop));
    }
    void Loop()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Loop].SetActive(true);
        PhaseManager.main.player.transform.position = loopPosition;
        StartCoroutine(PhaseTiming(loopTime, PhaseManager.main.Event_Onslaught));
    }

    #endregion

    #region Phase Timing

    IEnumerator PhaseTiming(float seconds, UnityEvent nextPhase)
    {
        yield return new WaitForSeconds(seconds);
        nextPhase?.Invoke();
    }

    #endregion
}

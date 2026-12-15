using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhaseHandler : MonoBehaviour
{
    // use manager enum phrases to refer to wanted object in phase list
    public GameObject[] phaseObjects;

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
    }
    void Fight()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Fight].SetActive(true);
    }
    void Chase()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Chase].SetActive(true);
    }
    void Puzzle()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Puzzle].SetActive(true);
    }
    void Transition()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Transition].SetActive(true);
    }
    void LastStand()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.LastStand].SetActive(true);
    }
    void Loop()
    {
        HideAll();
        phaseObjects[(int)PhaseManager.Phases.Loop].SetActive(true);
    }

    #endregion
}

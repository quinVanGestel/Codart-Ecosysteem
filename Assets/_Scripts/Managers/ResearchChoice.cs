
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResearchChoice : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown GoalDropdown;
    public bool Confirmed = false;

    public GameObject ConfirmButton;
    public GameObject QuestionText;
    public GameObject OrganismDropdown;
    public GameObject GameButtons;

    [Header("Goal")]
    public int SelectedGoal = 0;
    public List<string> Goals = new List<string>
    {
        "",
        "Wat eten Wolven allemaal?",
        "Herbivoren",
        "Planten"
    };

    private void Awake()
    {
        GameButtons.SetActive(false);
        QuestionText.SetActive(true);
        OrganismDropdown.SetActive(true);
        ConfirmButton.SetActive(true);
    }
    private void Start()
    {
        GoalDropdown.ClearOptions();

        GoalDropdown.AddOptions(Goals);

        GoalDropdown.onValueChanged.AddListener(OnGoalChanged);

        OnGoalChanged(GoalDropdown.value);
    }
    public void ConfirmGoal()
    {
        if (SelectedGoal != 0)
        {
            OrganismDropdown.SetActive(false);
            ConfirmButton.SetActive(false);
            QuestionText.SetActive(false);
            GameButtons.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Please select a researchable goal before confirming.");
        }
    }

    private void OnGoalChanged(int index)
    {
        SelectedGoal = index;

        Debug.Log("Ecosysteemdoel: " + Goals[SelectedGoal]);
    }
    void OnGUI()
    {
        GUI.Label(
            new Rect(10, 70, 300, 30),
            "Research Goal: " + Goals[SelectedGoal]
        );
    }
}


using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResearchChoice : MonoBehaviour
{
    [Header("UI")]
    public TMP_Dropdown GoalDropdown;
    public bool Confirmed = false;

    public GameObject GameButtons;
    public GameObject ResearchQuestion;
    public GameObject ResearchUI;
    public GameObject SunMoonSlider;

    [Header("Goal")]
    public int SelectedGoal = 0;
    public List<string> Goals = new List<string>();

    [Header("Conclusion")]
    public TMP_Text ConclusionText;

    [Header("Conclusion")]
    public List<GameObject> ConclusionUI;

    private bool concluded = false;

    private void Awake()
    {
        GameButtons.SetActive(false);
        ResearchQuestion.SetActive(false);
        ResearchUI.SetActive(true);
        SunMoonSlider.SetActive(false);

        foreach (GameObject ui in ConclusionUI)
        {
            if (ui != null)
                ui.SetActive(false);
        }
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
            Confirmed = true;

            ResearchUI.SetActive(false);
            GameButtons.SetActive(true);
            SunMoonSlider.SetActive(true);
        }
        else
        {
            Debug.LogWarning("Selecteer eerst een onderzoeksdoel.");
        }
    }

    private void OnGoalChanged(int index)
    {
        if (index < 0 || index >= Goals.Count)
            return;

        SelectedGoal = index;

        Debug.Log("Ecosysteemdoel: " + Goals[SelectedGoal]);
    }


    public void Conclusion()
    {
        GameButtons.SetActive(false);
        ResearchUI.SetActive(false);
        ResearchQuestion.SetActive(false);
        SunMoonSlider.SetActive(false);

        // Alle conclusion UI's uitzetten
        foreach (GameObject ui in ConclusionUI)
        {
            ui.SetActive(false);
        }

        // Alleen de geselecteerde vraag activeren
        if (SelectedGoal >= 0 && SelectedGoal < ConclusionUI.Count)
        {
            ConclusionUI[SelectedGoal].SetActive(true);
        }
    }

}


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
    public string SelectedGoal;

    private void Awake()
    {
        SelectedGoal = "";
        GameButtons.SetActive(false);
        QuestionText.SetActive(true);
        OrganismDropdown.SetActive(true);
        ConfirmButton.SetActive(true);
    }
    private void Start()
    {
        GoalDropdown.ClearOptions();

        GoalDropdown.AddOptions(new System.Collections.Generic.List<string>
        {
            "",
            "Carnivoren",
            "Herbivoren",
            "Planten"
        });

        GoalDropdown.onValueChanged.AddListener(OnGoalChanged);

        OnGoalChanged(GoalDropdown.value);
    }
    public void ConfirmGoal()
    {
        if (SelectedGoal != "")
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
        switch (index)
        {
            case 0:
                SelectedGoal = "";
                break;
            
            case 1:
                SelectedGoal = "Carnivoren";
                break;

            case 2:
                SelectedGoal = "Herbivoren";
                break;

            case 3:
                SelectedGoal = "Planten";
                break;
        }

        Debug.Log("Ecosysteemdoel: " + SelectedGoal);
    }
    void OnGUI()
    {
        GUI.Label(
            new Rect(10, 110, 300, 30),
            "Research Goal: " + SelectedGoal
        );
    }
}

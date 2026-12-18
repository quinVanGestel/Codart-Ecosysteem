
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class AnswerManager : MonoBehaviour
{
    [Header("Research")]
    public ResearchChoice ResearchChoice;

    [Header("Answer")]
    public int ChosenResearch;
    public int Answer;
    public int CorrectAnswer;

    private void Awake()
    {
        // ResearchChoice zoeken
        if (ResearchChoice == null)
        {
            ResearchChoice = FindObjectOfType<ResearchChoice>();
        }

        if (ResearchChoice == null)
        {
            Debug.LogError("ERROR: ResearchChoice niet gevonden!");
        }
        else
        {
            Debug.Log("ResearchChoice succesvol gevonden!");
        }
    }

    public void ClickAnswer(int answer)
    {
        Debug.Log("ClickAnswer aangeroepen! Gekozen antwoord: " + answer);

        if (ResearchChoice == null)
        {
            Debug.LogError("ResearchChoice is NULL!");
            return;
        }

        // Onderzoeksdoel ophalen
        ChosenResearch = ResearchChoice.SelectedGoal;
        Answer = answer;

        Debug.Log("SelectedGoal: " + ChosenResearch);
        Debug.Log("Gekozen antwoord: " + Answer);

        // Juiste antwoord bepalen
        switch (ChosenResearch)
        {
            case 1:
                CorrectAnswer = 1;
                break;

            case 2:
                CorrectAnswer = 4;
                break;

            case 3:
                CorrectAnswer = 3;
                break;

            default:
                Debug.LogError("Ongeldig onderzoeksdoel: " + ChosenResearch);
                return;
        }

        Debug.Log("CorrectAnswer: " + CorrectAnswer);

        // Antwoord controleren
        if (Answer == CorrectAnswer)
        {
            Debug.Log("CORRECT ANSWER!");
            UnityEngine.SceneManagement.SceneManager.LoadScene("Sucess");
        }
        else
        {
            Debug.Log("INCORRECT ANSWER!");
        }
    }
}

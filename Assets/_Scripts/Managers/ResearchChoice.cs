
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ResearchChoice : MonoBehaviour
{
    [Header("Goal")]
    public int SelectedGoal = 0;
    public List<string> Goals = new List<string>();

    public bool Confirmed = false;

    private TimeManager _timeManager;

    private GameObject _canvas;
    private GameObject _gameButtons;
    private GameObject _researchUI;
    private GameObject _sunMoonSlider;
    private GameObject _questionButtons;
    private GameObject _speedUpButton;

    public GameObject ResourceTextQuestion;

    private TMP_Dropdown GoalDropdown;
    public TMP_Text ConclusionText;

    private List<GameObject> Questions = new List<GameObject>();

    private void Awake()
    {
        // TimeManager ophalen
        _timeManager = FindObjectOfType<TimeManager>();

        if (_timeManager == null)
            Debug.LogError("TimeManager niet gevonden!");

        // Canvas ophalen
        _canvas = GameObject.Find("UI Canvas");

        if (_canvas == null)
        {
            Debug.LogError("UI Canvas niet gevonden!");
            return;
        }

        // UI-objecten ophalen
        _gameButtons = _canvas.transform.Find("Game Buttons")?.gameObject;
        _researchUI = _canvas.transform.Find("ResearchStart")?.gameObject;
        _sunMoonSlider = _canvas.transform.Find("Slider")?.gameObject;
        _questionButtons = _canvas.transform.Find("VraagButtons")?.gameObject;
        _speedUpButton = _canvas.transform.Find("SpeedUpButton")?.gameObject;

        // Dropdown ophalen
        if (_researchUI != null)
            GoalDropdown = _researchUI.GetComponentInChildren<TMP_Dropdown>(true);

        // Research tekst ophalen
        if (_questionButtons != null)
        {
            Transform textObject =
                _questionButtons.transform.Find("Researchtext (TMP)");

            if (textObject != null)
                ConclusionText = textObject.GetComponent<TMP_Text>();
        }

        // Vraagparents ophalen
        Questions.Clear();

        if (_questionButtons != null)
        {
            for (int i = 1; i <= 3; i++)
            {
                Transform question =
                    _questionButtons.transform.Find("Vraag[" + i + "]");

                if (question != null)
                {
                    Questions.Add(question.gameObject);
                }
                else
                {
                    Debug.LogWarning("Vraag[" + i + "] niet gevonden!");
                }
            }
        }

        // BEGINSTATUS VAN DE SCENE
        SetActive(_gameButtons, false);
        SetActive(_speedUpButton, false);
        SetActive(_researchUI, false);
        SetActive(_questionButtons, false);

        SetActive(_sunMoonSlider, true);
        SetActive(ResourceTextQuestion, true);

        SetQuestionsActive(false);

        // Timer standaard stoppen
        if (_timeManager != null)
            _timeManager.StopTimer();
    }

    private void Start()
    {
        if (GoalDropdown == null)
        {
            Debug.LogError("Dropdown niet gevonden!");
            return;
        }

        GoalDropdown.ClearOptions();
        GoalDropdown.AddOptions(Goals);

        GoalDropdown.onValueChanged.RemoveListener(OnGoalChanged);
        GoalDropdown.onValueChanged.AddListener(OnGoalChanged);

        OnGoalChanged(GoalDropdown.value);
    }

    // RESEARCH UI OPENEN
    public void OpenResearchUI()
    {
        if (Confirmed)
        {
            Debug.LogWarning("Onderzoek is al gestart!");
            return;
        }
        SetActive(_gameButtons, false);
        SetActive(_speedUpButton, false);
        SetActive(_sunMoonSlider, false);
        SetActive(_questionButtons, false);
        SetActive(ResourceTextQuestion, false);

        SetActive(_researchUI, true);

        Debug.Log("Research UI geopend!");
    }

    // RESEARCH DOEL BEVESTIGEN
    public void ConfirmGoal()
    {
        if (SelectedGoal == 0)
        {
            Debug.LogWarning("Selecteer eerst een onderzoeksdoel.");
            return;
        }

        if (_timeManager == null)
        {
            Debug.LogError("TimeManager ontbreekt!");
            return;
        }

        Confirmed = true;

        // Timer starten
        _timeManager.StartTimer();

        // ResearchStart volledig verbergen
        SetActive(_researchUI, false);

        // Overige UI instellen
        SetActive(_questionButtons, false);
        SetActive(ResourceTextQuestion, false);
        SetActive(_gameButtons, true);
        SetActive(_sunMoonSlider, true);
        SetActive(_speedUpButton, true);

        // Alle vragen verborgen houden
        SetQuestionsActive(false);

        Debug.Log("Onderzoek gestart! ResearchStart blijft verborgen.");
    }

    // ONDERZOEKSDOEL SELECTEREN
    private void OnGoalChanged(int index)
    {
        if (index < 0 || index >= Goals.Count)
            return;

        SelectedGoal = index;

        Debug.Log("Onderzoeksdoel: " + Goals[index]);
    }

    // ONDERZOEK AFRONDEN
    public void Conclusion()
    {
        if (!Confirmed)
        {
            Debug.LogWarning("Er is nog geen onderzoek gestart!");
            return;
        }

        if (_timeManager != null)
            _timeManager.StopTimer();

        // Alle andere UI verbergen
        SetActive(_gameButtons, false);
        SetActive(_researchUI, false);
        SetActive(_sunMoonSlider, false);

        // ResearchStart expliciet verborgen houden
        if (_researchUI != null)
            _researchUI.SetActive(false);

        SetQuestionsActive(false);

        // Vraagtekst instellen
        UpdateResearchQuestionText();

        // Alleen de eindvraag tonen
        SetActive(ResourceTextQuestion, true);
        SetActive(_questionButtons, true);

        int questionIndex = SelectedGoal - 1;

        if (questionIndex >= 0 && questionIndex < Questions.Count)
        {
            Questions[questionIndex].SetActive(true);
        }
        else
        {
            Debug.LogWarning("Geen vraag gevonden voor doel: " + SelectedGoal);
        }

        SetActive(_researchUI, false);
        Debug.Log("Onderzoek afgerond!");
    }

    // RESEARCH VRAAGTEKST INSTELLEN
    private void UpdateResearchQuestionText()
    {
        if (ConclusionText == null)
        {
            Debug.LogError("Researchtext (TMP) niet gevonden!");
            return;
        }

        if (SelectedGoal >= 0 && SelectedGoal < Goals.Count)
        {
            ConclusionText.text = Goals[SelectedGoal];

            Debug.Log("Researchvraag ingesteld: " + Goals[SelectedGoal]);
        }
    }

    // ALLE VRAGEN TONEN/VERBERGEN
    private void SetQuestionsActive(bool active)
    {
        foreach (GameObject question in Questions)
        {
            if (question != null)
                question.SetActive(active);
        }
    }

    // UI OBJECT TONEN/VERBERGEN
    private void SetActive(GameObject obj, bool active)
    {
        if (obj != null)
            obj.SetActive(active);
    }
}

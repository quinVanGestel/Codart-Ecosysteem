
using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public Light _directionalLight;
    public Slider _timeSlider;
    public GameObject Sun;

    public ResearchChoice _researchChoice;

    [Header("Day/Night Images")]
    [SerializeField] private Sprite dayImage;
    [SerializeField] private Sprite nightImage;

    [Header("Time Settings")]
    public float StartProgressTime = 0f;
    public float StartDayTime = 0f;

    [SerializeField] private float _endProgressTime = 120f;
    [SerializeField] private float _endDayTime = 60f;

    [SerializeField] private float _amount = 2f;

    public float TimeSpeed = 1f;
    private Image handleImage;

    private bool timerRunning = false;

    private static TimeManager _instance;

    public static TimeManager Instance
    {
        get => _instance;
        set
        {
            if (_instance != null && _instance != value)
                return;

            _instance = value;
        }
    }

    public float TimePassedSeconds => StartProgressTime;

    private void Awake()
    {
        Instance = this;

        _researchChoice = FindObjectOfType<ResearchChoice>();

        if (_researchChoice == null)
            Debug.LogError("ResearchChoice niet gevonden!");

        if (_timeSlider != null && _timeSlider.handleRect != null)
            handleImage = _timeSlider.handleRect.GetComponent<Image>();

        timerRunning = false;
        StartProgressTime = 0f;
        StartDayTime = 0f;
    }

    private void Update()
    {
        if (!timerRunning)
            return;

        DayNightCycle();
        GoToConclusion();
    }

    public void StartTimer()
    {
        StartProgressTime = 0f;
        StartDayTime = 0f;
        timerRunning = true;

        Debug.Log("Timer gestart!");
    }

    public void StopTimer()
    {
        timerRunning = false;
        Debug.Log("Timer gestopt!");
    }

    public void Fasterplsss()
    {
        TimeSpeed *= _amount;
    }

    public void Slowerplsss()
    {
        TimeSpeed /= _amount;
    }

    public void ResetSpeed()
    {
        TimeSpeed = 1f;
    }
    public void DayNightCycle()
    {
        if (_endDayTime <= 0f)
            return;

        // Algemene progress blijft doorlopen
        StartProgressTime += Time.deltaTime * TimeSpeed;

        // Zonlicht loopt van 0 tot 20 en reset daarna
        StartDayTime += Time.deltaTime * TimeSpeed;

        if (StartDayTime >= _endDayTime)
            StartDayTime = 0f;

        float progress = Mathf.Clamp01(StartProgressTime / _endProgressTime);

        // Dag/nacht op basis van de 20 seconden cyclus
        float sunmoonshine = StartDayTime / _endDayTime;

        if (_timeSlider != null)
            _timeSlider.value = progress;

        bool isDay = sunmoonshine < 0.5f;

        if (_directionalLight != null)
            _directionalLight.color = isDay ? Color.white : Color.black;

        if (handleImage != null)
            handleImage.sprite = isDay ? dayImage : nightImage;

        if (Sun != null)
            Sun.SetActive(isDay);
    }

    public void GoToConclusion()
    {
        if (StartProgressTime >= _endProgressTime)
        {
            // Alles stoppen
            StopTimer();

            // Zonlicht uitschakelen
            if (Sun != null)
                Sun.SetActive(false);

            if (_directionalLight != null)
                _directionalLight.enabled = false;

            // Progress op maximum zetten
            StartProgressTime = _endProgressTime;

            if (_timeSlider != null)
                _timeSlider.value = 1f;

            // Naar de resourcevraag
            if (_researchChoice != null)
            {
                _researchChoice.Conclusion();
            }
            else
            {
                Debug.LogError("ResearchChoice ontbreekt!");
            }
        }
    }
}

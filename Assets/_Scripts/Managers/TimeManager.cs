using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public float currentTimer = 0f;

    public Light _directionalLight;
    public Slider _timeSlider;
    public GameObject Sun;

    public ResearchChoice _researchChoice;

    [Header("Day/Night Images")]
    [SerializeField] private Sprite dayImage;
    [SerializeField] private Sprite nightImage;

    [Header("Time Settings")]
    [SerializeField] private float _maxTime = 120f;
    [SerializeField] private float _amount = 2f;

    private float timeSpeed = 1f;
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

    public float TimePassedSeconds => currentTimer;

    private void Awake()
    {
        Instance = this;

        // ResearchChoice automatisch ophalen
        _researchChoice = FindObjectOfType<ResearchChoice>();

        if (_researchChoice == null)
            Debug.LogError("ResearchChoice niet gevonden!");

        // Slider handle ophalen
        if (_timeSlider != null && _timeSlider.handleRect != null)
        {
            handleImage = _timeSlider.handleRect.GetComponent<Image>();
        }

        // Timer begint altijd uit
        timerRunning = false;
        currentTimer = 0f;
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
        currentTimer = 0f;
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
        timeSpeed *= _amount;
    }

    public void Slowerplsss()
    {
        timeSpeed /= _amount;
    }

    public void ResetSpeed()
    {
        timeSpeed = 1f;
    }

    public void DayNightCycle()
    {
        if (_maxTime <= 0f)
            return;

        currentTimer += Time.deltaTime * timeSpeed;

        float timecycle = (currentTimer % _maxTime) / _maxTime;

        if (_timeSlider != null)
            _timeSlider.value = timecycle;

        if (_directionalLight != null)
        {
            _directionalLight.color =
                Color.Lerp(Color.white, Color.black, timecycle);
        }

        if (handleImage != null)
        {
            if (timecycle < 0.5f) {
                handleImage.sprite = dayImage;
                Sun.SetActive(true);
                }
            else
            {
                handleImage.sprite = nightImage;
                Sun.SetActive(false);
            }
        }
    }

    public void GoToConclusion()
    {
        if (currentTimer >= _maxTime)
        {
            // Timer stoppen
            StopTimer();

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

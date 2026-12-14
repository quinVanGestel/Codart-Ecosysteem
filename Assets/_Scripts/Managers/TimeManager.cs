using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public float currentTimer = 0f;
    public Light _directionalLight;
    public Slider _timeSlider;
    private ResearchChoice _researchChoice;

    [Header("Day/Night Images")]
    [SerializeField] private Sprite dayImage;
    [SerializeField] private Sprite nightImage;

    [Header("Time Settings")]
    [SerializeField] private float _maxTime = 120f;
    [SerializeField] private float _amount = 2f;

    private float timeSpeed = 1f;
    private Image handleImage;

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

    void Awake()
    {
        Instance = this;

        if (_timeSlider != null && _timeSlider.handleRect != null)
        {
            handleImage = _timeSlider.handleRect.GetComponent<Image>();
        }

        _researchChoice = GetComponent<ResearchChoice>();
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

    public void Update()
    {
        DayNightCycle();
        GoToConclusion();
    }

    public void DayNightCycle()
    {
        currentTimer += Time.deltaTime * timeSpeed;

        float timecycle = (currentTimer % _maxTime) / _maxTime;

        if (_timeSlider != null)
        {
            _timeSlider.value = timecycle;
        }

        _directionalLight.color = Color.Lerp(Color.white, Color.black, timecycle);

        if (timecycle < 0.5f)
        {
            // DAG -> NACHT
            float t = timecycle / 0.5f;


            if (handleImage != null)
            {
                handleImage.sprite = dayImage;
            }
        }
        else
        {
            if (handleImage != null)
            {
                handleImage.sprite = nightImage;
            }
        }
    }


    public void GoToConclusion()
    {
        if (currentTimer >= _maxTime)
        {
            this.enabled = false; // Disable the TimeManager script to stop the Update loop
            _researchChoice.Conclusion();
        }
    }
}  
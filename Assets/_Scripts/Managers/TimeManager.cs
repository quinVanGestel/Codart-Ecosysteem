using UnityEngine;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    public float currentTimer = 1f;
    public Light _directionalLight;
    public Slider _timeSlider;

    [Header("Day/Night Images")]
    [SerializeField] private Sprite dayImage;
    [SerializeField] private Sprite nightImage;

    [Header("Time Settings")]
    [SerializeField] private float _amount = 2f;

    public float timeSpeed = 1f;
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
    }

    public void Fasterplsss()
    {
        timeSpeed = _amount;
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
        Debug.Log(Time.deltaTime);
        // Timer laten lopen
        currentTimer += Time.deltaTime * timeSpeed;
        Debug.Log(currentTimer);

        // Cyclus van 120 seconden
        // 60 seconden dag, 60 seconden nacht
        float timecycle = (currentTimer % 120f) / 120f;
        
        // Slider updaten
        _timeSlider.value = timecycle;

        if (timecycle < 0.5f)
        {
            // DAG: wit naar zwart
            float t = timecycle * 2f;

            _directionalLight.color = Color.Lerp(Color.white, Color.black, t);

            if (handleImage != null)
            {
                handleImage.sprite = dayImage;
                //sun Enable//
            }
            else
            {
                // NACHT: zwart naar wit
                t = (timecycle - 0.5f) * 2f;

                _directionalLight.color = Color.Lerp(Color.black, Color.white, t);

                if (handleImage != null)
                {
                    handleImage.sprite = nightImage;
                    //sun Disable//
                }
            }
        }
    }
}

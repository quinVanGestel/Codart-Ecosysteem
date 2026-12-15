using UnityEngine;

/// <summary>
/// AI: Plant subclass that progresses through visual growth stages and yields proportional energy when grazed.
/// </summary>
public class PaprikaGrowing : Plant
{
    #region Constants
    private const int MAX_GROWTH_STAGE = 3;
    private const int GREEN_STAGE = 1;
    private const int YELLOW_STAGE = 2;
    private const int RED_STAGE = 3;
    private const float DEFAULT_GROWTH_TIME = 5f;
    #endregion

    #region Inspector Fields
    [Header("Paprika Objects")]
    [Tooltip("Visual object scaled up once the plant reaches growth stage 1.")]
    public GameObject GreenPaprika;

    [Tooltip("Visual object scaled up once the plant reaches growth stage 2.")]
    public GameObject YellowPaprika;

    [Tooltip("Visual object scaled up once the plant reaches growth stage 3.")]
    public GameObject RedPaprika;

    [Header("Growth")]
    [Tooltip("Current fruit stage (0 = sprout, 3 = fully mature). Grazing reduces stage before destroying the plant.")]
    public int GrowthStage = 0;

    [Tooltip("Remaining seconds before advancing to the next growth stage.")]
    [SerializeField] private float _growthTime = 5f;

    [Tooltip("Scale units per second at which ripe paprika meshes grow toward their maximum scale.")]
    [SerializeField] private float growthSpeed = 0.2f;

    [Header("Maximum Scales")]
    [Tooltip("Target uniform local scale for the green paprika stage.")]
    public float GreenMaxScale = 0.534795f;

    [Tooltip("Target uniform local scale for the yellow paprika stage.")]
    public float YellowMaxScale = 0.71306f;

    [Tooltip("Target uniform local scale for the red paprika stage.")]
    public float RedMaxScale = 0.891325f;
    #endregion

    #region Private Fields
    private float _startScale = 0.01f;
    #endregion

    #region Consumption & Growth API
    /// <summary>
    /// AI: Transfers a proportional share of stored energy per growth stage when grazed above stage 0, or consumes the whole plant at stage 0.
    /// </summary>
    public override void OnConsumedBy(Entity consumer)
    {
        bool cannotConsume = consumer == null || IsDead;
        if (cannotConsume)
        {
            return;
        }

        bool hasExtraGrowthStage = GrowthStage > 0;
        if (hasExtraGrowthStage)
        {
            float energyShare = Energy / (GrowthStage + 1);
            // AI: Debug.Log($"{gameObject.name} grazed at stage {GrowthStage}, giving {energyShare} energy.");
            GiveEnergyTo(consumer, energyShare);
            GrowthStage--;
            return;
        }

        base.OnConsumedBy(consumer);
    }

    /// <summary>
    /// AI: Advances the growth stage timer and animates fruit scales toward their stage targets.
    /// </summary>
    public void Growing()
    {
        if (IsDead)
        {
            return;
        }

        bool reachedMaxStage = GrowthStage >= MAX_GROWTH_STAGE;
        if (reachedMaxStage)
        {
            GrowPaprika();
            return;
        }

        AdvanceGrowthStageTimer();
        GrowPaprika();
    }

    /// <summary>
    /// AI: Resets growth stage, timer, and fruit visual scales back to seedling state.
    /// </summary>
    public void ResetGrowth()
    {
        GrowthStage = 0;
        _growthTime = DEFAULT_GROWTH_TIME;
        InitialisePaprikaScales();
    }
    #endregion

    #region Unity Lifecycle
    protected override void Start()
    {
        base.Start();
        InitialisePaprikaScales();
    }

    protected override void Update()
    {
        base.Update();
        Growing();
    }

    protected override void OnInitialised()
    {
        // AI: Ensure newborn paprika offspring start at GrowthStage 0 instead of copying parent fruit size.
        ResetGrowth();
    }
    #endregion

    #region Private Growth Helpers
    private void InitialisePaprikaScales()
    {
        SetScale(GreenPaprika, _startScale);
        SetScale(YellowPaprika, _startScale);
        SetScale(RedPaprika, _startScale);
    }

    private void AdvanceGrowthStageTimer()
    {
        _growthTime -= Time.deltaTime;
        bool stageTimerExpired = _growthTime <= 0f;
        if (!stageTimerExpired)
        {
            return;
        }

        GrowthStage++;
        _growthTime = DEFAULT_GROWTH_TIME;
        Debug.Log($"Paprika GrowthStage: {GrowthStage}");
    }

    private void GrowPaprika()
    {
        if (GrowthStage >= GREEN_STAGE)
        {
            Grow(GreenPaprika, GreenMaxScale);
        }

        if (GrowthStage >= YELLOW_STAGE)
        {
            Grow(YellowPaprika, YellowMaxScale);
        }

        if (GrowthStage >= RED_STAGE)
        {
            Grow(RedPaprika, RedMaxScale);
        }
    }

    private void Grow(GameObject paprika, float maxScale)
    {
        bool missingPaprika = paprika == null;
        if (missingPaprika)
        {
            return;
        }

        float currentScale = paprika.transform.localScale.x;
        float newScale = Mathf.MoveTowards(
            currentScale,
            maxScale,
            growthSpeed * Time.deltaTime);

        newScale = Mathf.Clamp(newScale, _startScale, maxScale);
        paprika.transform.localScale = Vector3.one * newScale;
    }

    private void SetScale(GameObject paprika, float scale)
    {
        bool hasPaprika = paprika != null;
        if (!hasPaprika)
        {
            return;
        }

        paprika.transform.localScale = Vector3.one * scale;
    }
    #endregion
}



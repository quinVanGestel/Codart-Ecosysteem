
using UnityEngine;

public class PaprikaGrowing : MonoBehaviour
{
    [Header("Paprika Objects")]
    public GameObject GreenPaprika;
    public GameObject YellowPaprika;
    public GameObject RedPaprika;

    [Header("Growth")]
    public int GrowthStage = 0;
    [SerializeField] private float _growthTime = 5f;
    [SerializeField] private float growthSpeed = 0.2f;

    [Header("Maximum Scales")]
    public float GreenMaxScale = 0.534795f;
    public float YellowMaxScale = 0.71306f;
    public float RedMaxScale = 0.891325f;

    private float startScale = 0.01f;

    private void Start()
    {
        SetScale(GreenPaprika, startScale);
        SetScale(YellowPaprika, startScale);
        SetScale(RedPaprika, startScale);
    }

    private void Update()
    {
        Growing();
    }


    public void Growing()
    {
        if (GrowthStage >= 3)
        {
            GrowPaprika();
            return;
        }

        _growthTime -= Time.deltaTime;

        if (_growthTime <= 0f)
        {
            GrowthStage++;
            _growthTime = 5f;

            Debug.Log("Paprika GrowthStage: " + GrowthStage);
        }

        GrowPaprika();
    }



    private void GrowPaprika()
    {
        if (GrowthStage >= 1)
            Grow(GreenPaprika, GreenMaxScale);

        if (GrowthStage >= 2)
            Grow(YellowPaprika, YellowMaxScale);

        if (GrowthStage >= 3)
            Grow(RedPaprika, RedMaxScale);
    }


    private void Grow(GameObject paprika, float maxScale)
    {
        if (paprika == null)
            return;

        float currentScale = paprika.transform.localScale.x;

        float newScale = Mathf.MoveTowards(
            currentScale,
            maxScale,
            growthSpeed * Time.deltaTime
        );

        newScale = Mathf.Clamp(newScale, startScale, maxScale);

        paprika.transform.localScale = Vector3.one * newScale;
    }

    public void ResetGrowth()
    {
        GrowthStage = 0;
        _growthTime = 5f;

        SetScale(GreenPaprika, startScale);
        SetScale(YellowPaprika, startScale);
        SetScale(RedPaprika, startScale);
    }

    private void SetScale(GameObject paprika, float scale)
    {
        if (paprika != null)
            paprika.transform.localScale = Vector3.one * scale;
    }
}

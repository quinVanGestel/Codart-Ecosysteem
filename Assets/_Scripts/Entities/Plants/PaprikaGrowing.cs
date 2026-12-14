using Unity.VisualScripting;
using UnityEngine;

public class PaprikaGrowing : MonoBehaviour
{
    public GameObject GreenPaprika;
    public GameObject YellowPaprika;
    public GameObject RedPaprika;
    public int GrowthStage = 0; // 0 = None, 1 = Yellow, 2 = Red, 3 = Green
    private float _growthTime = 5f; // Time in seconds for each growth stage
    private HerbivoreTest herbivoretest;

    public void Start()
    {
        GreenPaprika.SetActive(false);
        YellowPaprika.SetActive(false);
        RedPaprika.SetActive(false);
    }
    private void Update()
    {
        Growing();
    }

    public void Growing()
    {
        if (GrowthStage < 3) _growthTime -= Time.deltaTime;
        if (_growthTime <= 0f)
        {
            GrowthStage++;
            _growthTime = 5f; // Reset growth time for the next stage
            UpdatePaprikaStage();
        }
    }
    private void UpdatePaprikaStage()
    {
        if (GrowthStage == 1) YellowPaprika.SetActive(true);
        if (GrowthStage == 2) RedPaprika.SetActive(true);
        if (GrowthStage == 3) GreenPaprika.SetActive(true);

    }
}

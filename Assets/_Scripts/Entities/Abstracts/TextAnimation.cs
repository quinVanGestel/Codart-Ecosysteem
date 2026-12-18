
using UnityEngine;

public class TextAnimation : MonoBehaviour
{
    [Header("Scale Animation")]
    public float AnimationSpeed = 1f;
    public float MinScale = 0.5f;
    public float MaxScale = 1.5f;

    [Header("Up and Down Animation")]
    public float MoveSpeed = 2f;
    public float MoveAmount = 10f;

    private Vector3 StartPosition;

    private void Start()
    {
        StartPosition = transform.localPosition;
    }

    private void Update()
    {
        ScaleAnimation();
        UpAndDownAnimation();   
    }

    public void ScaleAnimation()
    {
        // Zoom in and out
        float scale = Mathf.Lerp(
            MinScale,
            MaxScale,
            Mathf.PingPong(Time.time * AnimationSpeed, 1f)
        );

        transform.localScale = Vector3.one * scale;

    }
    public void UpAndDownAnimation()
    {
        float movement = Mathf.Sin(Time.time * MoveSpeed) * MoveAmount;
        transform.localPosition = StartPosition + Vector3.up * movement;

    }
}

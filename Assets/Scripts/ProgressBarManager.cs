using UnityEngine;
using UnityEngine.UI;

public class ProgressBarManager : MonoBehaviour
{
    public Image fillImage;
    public int totalCorrectNeeded = 5;
    public float maxFillAmount = 0.94f;

    [Header("Reward")]
    public GameObject star;   // ⭐ Star object

    private int currentCorrectCount = 0;

    void OnEnable()
    {
        ResetProgress();
    }

    public void AddCorrect()
    {
        currentCorrectCount++;

        float step = maxFillAmount / totalCorrectNeeded;
        float target = step * currentCorrectCount;

        fillImage.fillAmount = Mathf.Clamp(target, 0f, maxFillAmount);

        // ⭐ Activate star when completed
        if (currentCorrectCount >= totalCorrectNeeded)
        {
            if (star != null)
                star.SetActive(true);
        }
    }

    public void ResetProgress()
    {
        currentCorrectCount = 0;

        if (fillImage != null)
            fillImage.fillAmount = 0f;

        // ⭐ Hide star on reset
        if (star != null)
            star.SetActive(false);
    }
}

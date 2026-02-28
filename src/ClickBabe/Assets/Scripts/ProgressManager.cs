using UnityEngine;
using UnityEngine.UI;

public class ProgressManager : MonoBehaviour
{
    [Header("Progress Bar")]
    [SerializeField] private Slider progressBar;
    [SerializeField] private int maxProgress = 10000;
    [SerializeField] private int currentProgress = 0;

    [Header("Quarter Fills")]
    [SerializeField] private Image[] quarterFills;
    [SerializeField] private bool isVertical = false;
    [SerializeField] private bool reverseDirection = false;

    [Header("Score Decay")]
    [SerializeField] private float decayDelay = 0.3f;
    [SerializeField] private int decayAmount = 1;
    [SerializeField] private float decayInterval = 0.5f;

    private float timeSinceLastClick = 0f;
    private float decayTimer = 0f;
    private bool isDecaying = false;

    public int CurrentProgress => currentProgress;
    public int MaxProgress => maxProgress;

    private void Start()
    {
        progressBar.minValue = 0;
        progressBar.maxValue = maxProgress;
        progressBar.value = 0;

        InitializeQuarterFills();
    }

    private void Update()
    {
        if (currentProgress < maxProgress)
        {
            HandleScoreDecay();
        }
    }

    public void AddProgress(int amount)
    {
        currentProgress += amount;
        UpdateProgressBar();
        ResetDecay();
    }

    public void ReduceMaxProgress(float percentage)
    {
        maxProgress = maxProgress - (int)(maxProgress * percentage);
        progressBar.maxValue = maxProgress;
    }

    public void IncreaseDecayDelay(float amount)
    {
        decayDelay += amount;
    }

    public bool IsProgressComplete()
    {
        return currentProgress >= maxProgress;
    }

    private void InitializeQuarterFills()
    {
        if (quarterFills == null || quarterFills.Length == 0)
            return;

        foreach (var fill in quarterFills)
        {
            if (fill != null)
            {
                fill.fillAmount = 0f;
                fill.type = Image.Type.Filled;

                if (isVertical)
                {
                    fill.fillMethod = Image.FillMethod.Vertical;
                    fill.fillOrigin = reverseDirection ? (int)Image.OriginVertical.Top : (int)Image.OriginVertical.Bottom;
                }
                else
                {
                    fill.fillMethod = Image.FillMethod.Horizontal;
                    fill.fillOrigin = reverseDirection ? (int)Image.OriginHorizontal.Right : (int)Image.OriginHorizontal.Left;
                }
            }
        }
    }

    private void UpdateProgressBar()
    {
        progressBar.value = currentProgress;
        UpdateQuarterFills();
    }

    private void UpdateQuarterFills()
    {
        if (quarterFills == null || quarterFills.Length == 0)
            return;

        float quarterSize = maxProgress / 4f;

        for (int i = 0; i < quarterFills.Length; i++)
        {
            if (quarterFills[i] != null)
            {
                float quarterStartValue = i * quarterSize;
                float quarterEndValue = (i + 1) * quarterSize;

                if (currentProgress <= quarterStartValue)
                {
                    // Haven't reached this quarter yet
                    quarterFills[i].fillAmount = 0f;
                }
                else if (currentProgress >= quarterEndValue)
                {
                    // Completed this quarter
                    quarterFills[i].fillAmount = 1f;
                }
                else
                {
                    // Currently filling this quarter
                    float progressInQuarter = currentProgress - quarterStartValue;
                    quarterFills[i].fillAmount = progressInQuarter / quarterSize;
                }
            }
        }
    }

    private void ResetDecay()
    {
        timeSinceLastClick = 0f;
        isDecaying = false;
        decayTimer = 0f;
    }

    private void HandleScoreDecay()
    {
        timeSinceLastClick += Time.deltaTime;

        if (timeSinceLastClick >= decayDelay)
        {
            if (!isDecaying)
            {
                isDecaying = true;
                decayTimer = 0f;
            }

            decayTimer += Time.deltaTime;
            if (decayTimer >= decayInterval)
            {
                decayTimer = 0f;

                if (currentProgress > 0)
                {
                    currentProgress -= decayAmount;
                    if (currentProgress < 0)
                    {
                        currentProgress = 0;
                    }
                    UpdateProgressBar();
                }
            }
        }
    }
}
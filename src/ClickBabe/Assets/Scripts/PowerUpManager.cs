using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class PowerUpManager : MonoBehaviour
{
    [Header("Power Ups")]
    [SerializeField] private Button[] powerUpButtons;
    [SerializeField] private TMP_Text[] powerUpLevelTexts;

    [Header("Animation")]
    [SerializeField] private float shrinkScale = 0.9f;
    [SerializeField] private float animationDuration = 0.1f;

    private int[] powerUpLevels;
    private bool[] powerUpUsedOnce;
    private Coroutine[] powerUpAnimationCoroutines;
    private Dictionary<Transform, Vector3> originalScales = new Dictionary<Transform, Vector3>();

    private ClickCounter clickCounter;
    private ProgressManager progressManager;

    private void Start()
    {
        clickCounter = FindAnyObjectByType<ClickCounter>();
        progressManager = FindAnyObjectByType<ProgressManager>();

        powerUpLevels = new int[powerUpLevelTexts.Length];
        powerUpAnimationCoroutines = new Coroutine[powerUpButtons.Length];
        powerUpUsedOnce = new bool[powerUpButtons.Length];

        for (int i = 0; i < powerUpLevelTexts.Length; i++)
        {
            powerUpLevels[i] = 1;
            powerUpLevelTexts[i].text = "Level " + powerUpLevels[i];
            powerUpUsedOnce[i] = false;
        }

        foreach (var powerUp in powerUpButtons)
        {
            originalScales[powerUp.transform] = powerUp.transform.localScale;
        }

        for (int i = 0; i < powerUpButtons.Length; i++)
        {
            int index = i;
            powerUpButtons[i].onClick.AddListener(() => OnPowerUpClick(index));
        }
    }

    private void OnPowerUpClick(int powerUpIndex)
    {
        if (powerUpAnimationCoroutines[powerUpIndex] != null)
        {
            StopCoroutine(powerUpAnimationCoroutines[powerUpIndex]);
            powerUpButtons[powerUpIndex].transform.localScale = originalScales[powerUpButtons[powerUpIndex].transform];
        }
        powerUpAnimationCoroutines[powerUpIndex] = StartCoroutine(ClickAnimation(powerUpButtons[powerUpIndex].transform, originalScales[powerUpButtons[powerUpIndex].transform]));

        switch (powerUpIndex)
        {
            case 0:
                if (clickCounter.CanAfford(200))
                {
                    clickCounter.RemoveClicks(200);
                    clickCounter.IncreaseMultiplier(1);
                    UpdatePowerUpLevel(0);
                    Debug.Log("Power-Up 0: +1 Clicks Per Click");
                }
                else
                {
                    Debug.Log("Insufficient Clicks");
                }
                break;

            case 1:
                if (clickCounter.CanAfford(500))
                {
                    clickCounter.RemoveClicks(500);
                    clickCounter.MultiplyMultiplier(2);
                    UpdatePowerUpLevel(1);
                    Debug.Log("Power-Up 1: 2x Multiplier!");
                }
                else
                {
                    Debug.Log("Insufficient Clicks");
                }
                break;

            case 2:
                if (clickCounter.CanAfford(1000))
                {
                    clickCounter.RemoveClicks(1000);
                    progressManager.IncreaseDecayDelay(0.2f);
                    UpdatePowerUpLevel(2);
                    Debug.Log("Power-Up 2: Delay Decay Increased!");
                }
                else
                {
                    Debug.Log("Insufficient Clicks");
                }
                break;

            case 3:
                if (powerUpUsedOnce[3])
                {
                    break;
                }
                if (clickCounter.CanAfford(3000))
                {
                    clickCounter.RemoveClicks(3000);
                    progressManager.ReduceMaxProgress(0.2f);
                    UpdatePowerUpLevel(3);
                    powerUpUsedOnce[3] = true;
                    powerUpButtons[powerUpIndex].interactable = false;
                    Debug.Log("Power-Up 3: Max Progress Reduced!");
                }
                else
                {
                    Debug.Log("Insufficient Clicks");
                }
                break;

            default:
                Debug.Log($"Power-Up {powerUpIndex} clicked - No effect assigned yet");
                break;
        }
    }

    private void UpdatePowerUpLevel(int powerUpIndex)
    {
        powerUpLevels[powerUpIndex]++;
        powerUpLevelTexts[powerUpIndex].text = "Level " + powerUpLevels[powerUpIndex];
    }

    private IEnumerator ClickAnimation(Transform target, Vector3 originalScale)
    {
        Vector3 shrunkScale = originalScale * shrinkScale;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            target.localScale = Vector3.Lerp(originalScale, shrunkScale, elapsed / animationDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        elapsed = 0f;

        while (elapsed < animationDuration)
        {
            target.localScale = Vector3.Lerp(shrunkScale, originalScale, elapsed / animationDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        target.localScale = originalScale;
    }
}
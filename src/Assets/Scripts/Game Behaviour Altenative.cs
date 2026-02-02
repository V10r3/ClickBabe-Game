using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;

public class GameBehaviourAltenative : MonoBehaviour
{
    public int SceneNumber;
    [Header("Click Counter")]
    public TMP_Text Currency;
    [SerializeField] private int Counter;

    [Header("Character")]
    public Button CharacterObject;
    public GameObject[] PlayerSprite;
    public GameObject HeartEffect;

    [Header("Animation")]
    public float shrinkScale = 0.9f;
    public float animationDuration = 0.1f;
    public float heartFadeDuration = 0.5f;
    public float heartFloatDistance = 50f;

    [Header("Score Decay")]
    public float decayDelay = 0.3f;
    public int decayAmount = 1;
    public float decayInterval = 0.5f;

    [Header("Power Ups")]
    public Button[] PowerUps;
    public TMP_Text[] PowerUpLevel;

    [Header("Progress Bar")]
    public Slider ProgressBar;

    [Header("Splash Art")]
    public Button SplashScreen;

    

    [SerializeField]  private int maxProgress = 10000;


    [SerializeField] private int currentClicks = 0;
    private int Multiplier = 1;
    private int[] powerUpLevels;
    private bool[] powerUpUsedOnce;

    private float timeSinceLastClick = 0f;
    private float decayTimer = 0f;
    private bool isDecaying = false;


    private Coroutine playerAnimationCoroutine;
    private Coroutine[] powerUpAnimationCoroutines;
    
    private Vector3 playerOriginalScale;
    private Dictionary<Transform, Vector3> originalScales = new Dictionary<Transform, Vector3>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

        ProgressBar.minValue = 0;
        ProgressBar.maxValue = maxProgress;
        ProgressBar.value = 0;

        powerUpLevels = new int[PowerUpLevel.Length];
        powerUpAnimationCoroutines = new Coroutine[PowerUps.Length];
        powerUpUsedOnce = new bool[PowerUps.Length];

        for (int i = 0; i < PowerUpLevel.Length; i++)
        {
            powerUpLevels[i] = 1;
            PowerUpLevel[i].text = "Level " + powerUpLevels[i];
            powerUpUsedOnce[i] = false;
        }
        
        playerOriginalScale = CharacterObject.transform.localScale;
        foreach (var powerUp in PowerUps)
        {
            originalScales[powerUp.transform] = powerUp.transform.localScale;
        }

        CharacterObject.onClick.AddListener(OnPlayerClick);

        for (int i = 0; i < PowerUps.Length; i++)
        {
            int index = i;
            PowerUps[i].onClick.AddListener(() => OnPowerUpClick(index));
        }
        SplashScreen.gameObject.SetActive(false);
        SplashScreen.onClick.AddListener(OnPlayerSplashClick);

    }


    // Update is called once per frame
    void Update()
    {
        if (currentClicks != maxProgress && currentClicks < maxProgress)
        {
            HandleScoreDecay();

            switch (currentClicks)
            {
                case 2500:
                    UpdateCharacterSprite(currentClicks);
                    Debug.Log("Swapped Sprite"); break;
                case 5000: UpdateCharacterSprite(currentClicks); break;
            }
        }
        else
        {
            SplashScreen.gameObject.SetActive(true);
        }
    }

    void AddCounter()
    {
        currentClicks += Multiplier;
        Counter += Multiplier;
        UpdateCounter();
        UpdateProgressBar();

        timeSinceLastClick = 0f;
        isDecaying = false;
        decayTimer = 0f;
    }
    void UpdateCounter()
    {
        Currency.text = Counter.ToString();
    }

    void UpdateCharacterSprite(int clicks)
    {
        switch (clicks)
        {
            case 2500:
                PlayerSprite[0].SetActive(false);
                PlayerSprite[1].SetActive(true);
                break;
            case 5000:
                PlayerSprite[1].SetActive(false);
                PlayerSprite[2].SetActive(true);
                break;
        }
    }

    void UpdateProgressBar()
    {
        ProgressBar.value = currentClicks;
    }

    void OnPlayerClick()
    {
        AddCounter();

        if (Mouse.current != null)
        {
            SpawnHeartEffect(Mouse.current.position.ReadValue());
        }

        // Animate player
        if (playerAnimationCoroutine != null)
        {
            StopCoroutine(playerAnimationCoroutine);
            CharacterObject.transform.localScale = playerOriginalScale;
        }
        playerAnimationCoroutine = StartCoroutine(ClickAnimation(CharacterObject.transform, playerOriginalScale));
    }

    void OnPowerUpClick(int powerUpIndex)
    {
        if (powerUpAnimationCoroutines[powerUpIndex] != null)
        {
            StopCoroutine(powerUpAnimationCoroutines[powerUpIndex]);
            PowerUps[powerUpIndex].transform.localScale = originalScales[PowerUps[powerUpIndex].transform];
        }
        powerUpAnimationCoroutines[powerUpIndex] = StartCoroutine(ClickAnimation(PowerUps[powerUpIndex].transform, originalScales[PowerUps[powerUpIndex].transform]));

        switch (powerUpIndex)
        {
            case 0:
                if (Counter >= 200)
                {
                    Counter -= 200;
                    Multiplier++;
                    UpdatePowerUpLevel(0);
                    UpdateCounter();
                    Debug.Log("Power-Up 0: +1 Clicks Per Click");
                }
                else
                {
                    Debug.Log("Insufficient Clicks");
                }
                break;

            case 1:
                if (Counter >= 500)
                {
                    Counter -= 500;
                    Multiplier *= 2;
                    UpdatePowerUpLevel(1);
                    UpdateCounter();
                    Debug.Log("Power-Up 1: 2x Multiplier!");
                }
                else
                {
                    Debug.Log("Insufficient Clicks");
                }
                break;

            case 2:
                if (Counter >= 1000)
                {
                    Counter -= 1000;
                    decayDelay += 0.2f;
                    UpdatePowerUpLevel(2);
                    UpdateCounter();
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
                if (Counter >= 3000)
                {
                    Counter -= 3000;
                    maxProgress = maxProgress - (int) (maxProgress * 0.2);
                    UpdatePowerUpLevel(3);
                    UpdateCounter();
                    powerUpUsedOnce[3] = true;
                    PowerUps[powerUpIndex].interactable = false;
                    Debug.Log("Power-Up 3: 4x Multiplier!");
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

    void SpawnHeartEffect(Vector2 screenPosition)
    {
        GameObject heart = Instantiate(HeartEffect, transform);
        RectTransform heartRect = heart.GetComponent<RectTransform>();
        if (heartRect != null)
        {
            heartRect.position = screenPosition;
        }
        Image heartImage = heart.GetComponent<Image>();
        {
            heartImage.raycastTarget = false;
        }
        StartCoroutine(HeartEffectAnimation(heart));
    }

    IEnumerator HeartEffectAnimation(GameObject heart)
    {
        RectTransform heartRect = heart.GetComponent<RectTransform>();
        CanvasGroup canvasGroup = heart.GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = heart.AddComponent<CanvasGroup>();
        }

        Vector3 startPosition = heartRect.position;
        Vector3 endPosition = startPosition + Vector3.up * heartFloatDistance;
        float elapsed = 0f;

        while (elapsed < heartFadeDuration)
        {
            elapsed += Time.deltaTime;
            float progress = elapsed / heartFadeDuration;
            heartRect.position = Vector3.Lerp(startPosition, endPosition, progress);
            canvasGroup.alpha = 1f - progress;
            yield return null;
        }

        Destroy(heart);
    }
    void UpdatePowerUpLevel(int powerUpIndex)
    {
        powerUpLevels[powerUpIndex]++;
        PowerUpLevel[powerUpIndex].text = "Level " + powerUpLevels[powerUpIndex];
    }

    IEnumerator ClickAnimation(Transform target, Vector3 originalScale)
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
    void HandleScoreDecay()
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

                if (currentClicks > 0)
                {
                    currentClicks -= decayAmount;
                    Debug.Log(currentClicks);
                    Debug.Log(ProgressBar.value);
                    if (currentClicks < 0)
                    {
                        currentClicks = 0;
                    }
                    UpdateProgressBar();
                }
            }
        }
    }

    void OnPlayerSplashClick()
    {
        SceneManager.LoadScene(SceneNumber + 1);
    }
}
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
public class GameBehaviour : MonoBehaviour
{
    public int SceneNumber;
    [Header("Click Counter")]
    public TMP_Text Currency;
    int Counter;

    [Header("Character")]
    public GameObject Player;
    public GameObject[] PlayerSprite;
    public GameObject HearEffect;

    [Header("Animation")]
    public float shrinkScale = 0.9f;
    public float animationDuration = 0.1f;

    [Header("Score Decay")]
    public float decayDelay = 0.3f;
    public int decayAmount = 1;
    public float decayInterval = 0.5f;

    [Header("Power Ups")]
    public GameObject[] PowerUps;
    public TMP_Text[] PowerUpLevel;

    [Header("Progress Bar")]
    public Slider ProgressBar;

    int maxProgress = 10000;


    private int currentClicks = 0;
    private int Multiplier = 1;

    private bool isHoveringPlayer = false;
    private int hoveredPowerUpIndex = -1;
    private int[] powerUpLevels;

    private float timeSinceLastClick = 0f;
    private float decayTimer = 0f;
    private bool isDecaying = false;

    private Coroutine playerAnimationCoroutine;
    private Coroutine[] powerUpAnimationCoroutines;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ProgressBar.minValue = 0;
        ProgressBar.maxValue = maxProgress;
        ProgressBar.value = 0;

        powerUpLevels = new int[PowerUpLevel.Length];
        powerUpAnimationCoroutines = new Coroutine[PowerUps.Length];
        for (int i = 0; i < PowerUpLevel.Length; i++)
        {
            powerUpLevels[i] = 1;
            PowerUpLevel[i].text = "Level " + powerUpLevels[i];
        }

        EventTrigger trigger = Player.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = Player.AddComponent<EventTrigger>();
        }

        EventTrigger.Entry entryEnter = new EventTrigger.Entry();
        entryEnter.eventID = EventTriggerType.PointerEnter;
        entryEnter.callback.AddListener((data) => { OnPointerEnterPlayer((PointerEventData)data); });
        trigger.triggers.Add(entryEnter);
        EventTrigger.Entry entryExit = new EventTrigger.Entry();
        entryExit.eventID = EventTriggerType.PointerExit;
        entryExit.callback.AddListener((data) => { OnPointerExitPlayer((PointerEventData)data); });
        trigger.triggers.Add(entryExit);

        for (int i = 0; i < PowerUps.Length; i++)
        {
            int index = i;

            EventTrigger triggerPowerUp = PowerUps[i].GetComponent<EventTrigger>();
            if (triggerPowerUp == null)
            {
                triggerPowerUp = PowerUps[i].AddComponent<EventTrigger>();
            }

            EventTrigger.Entry powerUpEnter = new EventTrigger.Entry();
            powerUpEnter.eventID = EventTriggerType.PointerEnter;
            powerUpEnter.callback.AddListener((data) => { OnPointerEnterPowerUp((PointerEventData)data, index); });
            triggerPowerUp.triggers.Add(powerUpEnter);

            EventTrigger.Entry powerUpExit = new EventTrigger.Entry();
            powerUpExit.eventID = EventTriggerType.PointerExit;
            powerUpExit.callback.AddListener((data) => { OnPointerExitPowerUp((PointerEventData)data); });
            triggerPowerUp.triggers.Add(powerUpExit);

            EventTrigger.Entry powerUpClick = new EventTrigger.Entry();
            powerUpClick.eventID = EventTriggerType.PointerClick;
            powerUpClick.callback.AddListener((data) => { OnClickPowerUp((PointerEventData)data, index); });
            triggerPowerUp.triggers.Add(powerUpClick);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if ( currentClicks != maxProgress && currentClicks < maxProgress)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && isHoveringPlayer)
            {
                AddCounter();
                if (playerAnimationCoroutine != null)
                {
                    StopCoroutine(playerAnimationCoroutine);
                    Player.transform.localScale = Vector3.one; // Reset to original scale
                }
                playerAnimationCoroutine = StartCoroutine(ClickAnimation(Player.transform));

            }

            HandleScoreDecay();

            switch (currentClicks)
            {
                case 250: UpdateCharacterSprite(currentClicks);
                    break;
                case 500: UpdateCharacterSprite(currentClicks);
                    break;
                case 750: UpdateCharacterSprite(currentClicks);
                    break;
                case 1000: UpdateCharacterSprite(currentClicks);
                    break;
                
            }
        }
        else
        {
            SceneManager.LoadScene(SceneNumber+1);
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
            case 200: PlayerSprite[0].SetActive(false);
                PlayerSprite[1].SetActive(true);
                    break; 
        }
    }

    void UpdateProgressBar()
    {
        ProgressBar.value = currentClicks;
    }

   void OnPointerEnterPlayer(PointerEventData data)
    {
        isHoveringPlayer = true;
    }

    void OnPointerExitPlayer(PointerEventData data)
    {
        isHoveringPlayer = false;
    }

    void OnPointerEnterPowerUp(PointerEventData data, int powerUpIndex)
    {
        hoveredPowerUpIndex = powerUpIndex;
    }

    void OnPointerExitPowerUp(PointerEventData data)
    {
        hoveredPowerUpIndex = -1;
    }

    void OnClickPowerUp(PointerEventData data, int powerUpIndex)
    {
        if (powerUpAnimationCoroutines[powerUpIndex] != null)
        {
            StopCoroutine(powerUpAnimationCoroutines[powerUpIndex]);
            PowerUps[powerUpIndex].transform.localScale = Vector3.one; // Reset to original scale
        }
        powerUpAnimationCoroutines[powerUpIndex] = StartCoroutine(ClickAnimation(PowerUps[powerUpIndex].transform));

        switch (powerUpIndex)
        {
            case 0:
                if (Counter > 0 && Counter >= 200)
                {
                    Counter = Counter - 200;
                    Multiplier++;
                    UpdatePowerUpLevel(0);
                    UpdateCounter();
                    UpdateProgressBar();
                    Debug.Log("Power-Up 0: +1 Clicks Per Click");
                }
                else
                    Debug.Log("Insufficient Clicks");
                    break;

            case 1:
                if (Counter > 0 && Counter >= 500)
                {
                    Counter = Counter - 500;
                    Multiplier = Multiplier * 2;
                    UpdatePowerUpLevel(1);
                    UpdateCounter();
                    UpdateProgressBar();
                    Debug.Log("Power-Up 0: 2x Multiplier!");
                }
                else
                    Debug.Log("Insufficient Clicks");
                break;

            case 2:
                if(Counter > 0 && Counter >= 800)
                {
                    Counter = Counter - 800;
                    Multiplier = Multiplier * 3;
                    UpdatePowerUpLevel(2);
                    UpdateCounter();
                    UpdateProgressBar();
                    Debug.Log("Power-Up 0: 3x Multiplier!");
                }
                else
                    Debug.Log("Insufficient Clicks");
                break;

            case 3:
                if(Counter > 0 && Counter >= 1000)
                {
                    Counter = Counter    - 1000;
                    Multiplier = Multiplier * 4;
                    UpdatePowerUpLevel(3);
                    UpdateCounter();
                    UpdateProgressBar();
                    Debug.Log("Power-Up 0: 4wx Multiplier!");
                }
                else
                    Debug.Log("Insufficient Clicks");
                break;

            default:
                Debug.Log($"Power-Up {powerUpIndex} clicked - No effect assigned yet");
                break;
        }
    }
    void UpdatePowerUpLevel(int powerUpIndex)
    {
        powerUpLevels[powerUpIndex]++;
        PowerUpLevel[powerUpIndex].text = "Level " + powerUpLevels[powerUpIndex];
    }
    IEnumerator ClickAnimation(Transform target)
    {
        Vector3 originalScale = target.localScale;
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
}

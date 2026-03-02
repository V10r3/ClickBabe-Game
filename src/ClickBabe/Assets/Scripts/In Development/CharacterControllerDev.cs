using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class CharacterControllerDev : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] private Button characterButton;
    [SerializeField] private GameObject[] baseSprites;
    [SerializeField] private GameObject[] clickSprites;
    [SerializeField] private GameObject heartEffectPrefab;

    [Header("Animation")]
    [SerializeField] private float shrinkScale = 0.9f;
    [SerializeField] private float animationDuration = 0.1f;
    [SerializeField] private float heartFadeDuration = 0.5f;
    [SerializeField] private float heartFloatDistance = 50f;

    [Header("Sprite Click Animation")]
    [SerializeField] private float spriteDisplayDuration = 0.2f;

    private Vector3 originalScale;
    private Coroutine animationCoroutine;
    private Coroutine spriteCoroutine;
    private int baseSpriteIndex = 0;

    public event System.Action OnCharacterClicked;

    private void Start()
    {
        originalScale = characterButton.transform.localScale;
        characterButton.onClick.AddListener(HandleClick);
        
        // Ensure only first base sprite is active at start
        InitializeSprites();
    }

    private void InitializeSprites()
    {
        for (int i = 0; i < baseSprites.Length; i++)
        {
            baseSprites[i].SetActive(i == 0);
        }

        for (int i = 0; i < clickSprites.Length; i++)
        {
            clickSprites[i].SetActive(false);
        }
    }

    private void HandleClick()
    {
        OnCharacterClicked?.Invoke();

        if (Mouse.current != null)
        {
            SpawnHeartEffect(Mouse.current.position.ReadValue());
        }

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            characterButton.transform.localScale = originalScale;
        }
        animationCoroutine = StartCoroutine(ClickAnimation());

        // Sprite switch animation
        if (spriteCoroutine != null)
        {
            StopCoroutine(spriteCoroutine);
        }
        spriteCoroutine = StartCoroutine(SpriteClickAnimation());
    }

    public void UpdateSprite(int currentProgress, int maxProgress)
    {
        if (maxProgress == 0) return;

        float progressPercentage = (float)currentProgress / maxProgress;
        int targetBaseSpriteIndex = 0;

        // Determine base sprite based on progress (every 25%)
        if (progressPercentage >= 0.75f && baseSprites.Length > 3)
        {
            targetBaseSpriteIndex = 3;
        }
        else if (progressPercentage >= 0.5f && baseSprites.Length > 2)
        {
            targetBaseSpriteIndex = 2;
        }
        else if (progressPercentage >= 0.25f && baseSprites.Length > 1)
        {
            targetBaseSpriteIndex = 1;
        }

        // Only update if base sprite needs to change
        if (targetBaseSpriteIndex != baseSpriteIndex)
        {
            baseSpriteIndex = targetBaseSpriteIndex;
            SetBaseSprite(baseSpriteIndex);
            Debug.Log($"Base sprite changed to {baseSpriteIndex} at {progressPercentage:P0}");
        }
    }

    private IEnumerator SpriteClickAnimation()
    {
        // Check if click sprite exists for current base sprite
        if (baseSpriteIndex < clickSprites.Length && clickSprites[baseSpriteIndex] != null)
        {
            // Switch to click sprite
            SetClickSprite(baseSpriteIndex);

            // Wait for display duration
            yield return new WaitForSeconds(spriteDisplayDuration);

            // Return to base sprite
            SetBaseSprite(baseSpriteIndex);
        }
    }

    private void SetBaseSprite(int spriteIndex)
    {
        if (spriteIndex >= baseSprites.Length) return;

        // Deactivate all sprites
        for (int i = 0; i < baseSprites.Length; i++)
        {
            baseSprites[i].SetActive(false);
        }

        for (int i = 0; i < clickSprites.Length; i++)
        {
            clickSprites[i].SetActive(false);
        }

        // Activate target base sprite
        baseSprites[spriteIndex].SetActive(true);
    }

    private void SetClickSprite(int spriteIndex)
    {
        if (spriteIndex >= clickSprites.Length) return;

        // Deactivate all sprites
        for (int i = 0; i < baseSprites.Length; i++)
        {
            baseSprites[i].SetActive(false);
        }

        for (int i = 0; i < clickSprites.Length; i++)
        {
            clickSprites[i].SetActive(false);
        }

        // Activate target click sprite
        clickSprites[spriteIndex].SetActive(true);
    }

    private void SpawnHeartEffect(Vector2 screenPosition)
    {
        GameObject heart = Instantiate(heartEffectPrefab, transform);
        RectTransform heartRect = heart.GetComponent<RectTransform>();
        if (heartRect != null)
        {
            heartRect.position = screenPosition;
        }

        Image heartImage = heart.GetComponent<Image>();
        if (heartImage != null)
        {
            heartImage.raycastTarget = false;
        }

        StartCoroutine(HeartEffectAnimation(heart));
    }

    private IEnumerator HeartEffectAnimation(GameObject heart)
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

    private IEnumerator ClickAnimation()
    {
        Vector3 shrunkScale = originalScale * shrinkScale;
        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            characterButton.transform.localScale = Vector3.Lerp(originalScale, shrunkScale, elapsed / animationDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        elapsed = 0f;

        while (elapsed < animationDuration)
        {
            characterButton.transform.localScale = Vector3.Lerp(shrunkScale, originalScale, elapsed / animationDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        characterButton.transform.localScale = originalScale;
    }
}
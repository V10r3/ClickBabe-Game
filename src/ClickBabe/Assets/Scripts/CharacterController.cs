using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class CharacterController : MonoBehaviour
{
    [Header("Character")]
    [SerializeField] private Button characterButton;
    [SerializeField] private GameObject[] playerSprites;
    [SerializeField] private GameObject heartEffectPrefab;

    [Header("Animation")]
    [SerializeField] private float shrinkScale = 0.9f;
    [SerializeField] private float animationDuration = 0.1f;
    [SerializeField] private float heartFadeDuration = 0.5f;
    [SerializeField] private float heartFloatDistance = 50f;

    [Header("Sprite Thresholds")]
    [SerializeField] private float[] spriteThresholds = new float[] { 0.25f, 0.5f };

    private Vector3 originalScale;
    private Coroutine animationCoroutine;
    private int currentSpriteIndex = 0;

    public event System.Action OnCharacterClicked;

    private void Start()
    {
        originalScale = characterButton.transform.localScale;
        characterButton.onClick.AddListener(HandleClick);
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
    }

    public void UpdateSprite(int currentProgress, int maxProgress)
    {
        if (maxProgress == 0) return;

        float progressPercentage = (float)currentProgress / maxProgress;
        int targetSpriteIndex = 0;

        // Determine which sprite should be active based on percentage
        for (int i = 0; i < spriteThresholds.Length; i++)
        {
            if (progressPercentage >= spriteThresholds[i])
            {
                targetSpriteIndex = i + 1;
            }
        }

        // Only update if sprite needs to change
        if (targetSpriteIndex != currentSpriteIndex && targetSpriteIndex < playerSprites.Length)
        {
            playerSprites[currentSpriteIndex].SetActive(false);
            playerSprites[targetSpriteIndex].SetActive(true);
            currentSpriteIndex = targetSpriteIndex;
            Debug.Log($"Swapped to Sprite {currentSpriteIndex} at {progressPercentage:P0}");
        }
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
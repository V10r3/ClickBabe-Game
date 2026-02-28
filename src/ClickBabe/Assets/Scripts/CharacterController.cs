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

    private Vector3 originalScale;
    private Coroutine animationCoroutine;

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

    public void UpdateSprite(int progressValue)
    {
        switch (progressValue)
        {
            case 2500:
                playerSprites[0].SetActive(false);
                playerSprites[1].SetActive(true);
                Debug.Log("Swapped Sprite");
                break;
            case 5000:
                playerSprites[1].SetActive(false);
                playerSprites[2].SetActive(true);
                break;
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
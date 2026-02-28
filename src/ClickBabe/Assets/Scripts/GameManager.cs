using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private int sceneNumber;

    [Header("Splash Screen")]
    [SerializeField] private Button splashScreen;

    private ClickCounter clickCounter;
    private ProgressManager progressManager;
    private CharacterController characterController;

    private void Start()
    {
        clickCounter = FindAnyObjectByType<ClickCounter>();
        progressManager = FindAnyObjectByType<ProgressManager>();
        characterController = FindAnyObjectByType<CharacterController>();

        splashScreen.gameObject.SetActive(false);
        splashScreen.onClick.AddListener(OnSplashScreenClick);

        if (characterController != null)
        {
            characterController.OnCharacterClicked += OnCharacterClicked;
        }
    }

    private void Update()
    {
        if (progressManager.IsProgressComplete())
        {
            splashScreen.gameObject.SetActive(true);
        }
        else
        {
            CheckSpriteUpdates();
        }
    }

    private void OnCharacterClicked()
    {
        clickCounter.AddClicks(clickCounter.Multiplier);
        progressManager.AddProgress(clickCounter.Multiplier);
    }

    private void CheckSpriteUpdates()
    {
        int currentProgress = progressManager.CurrentProgress;

        if (currentProgress == 2500 || currentProgress == 5000)
        {
            characterController.UpdateSprite(currentProgress);
        }
    }

    private void OnSplashScreenClick()
    {
        SceneManager.LoadScene(sceneNumber + 1);
    }

    private void OnDestroy()
    {
        if (characterController != null)
        {
            characterController.OnCharacterClicked -= OnCharacterClicked;
        }
    }
}
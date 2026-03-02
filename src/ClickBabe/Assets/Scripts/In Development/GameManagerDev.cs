using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManageDev : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private int sceneNumber;

    [Header("Splash Screen")]
    [SerializeField] private Button splashScreen;

    private ClickCounter clickCounter;
    private ProgressManager progressManager;
    private CharacterControllerDev characterController;

    private void Start()
    {
        clickCounter = FindAnyObjectByType<ClickCounter>();
        progressManager = FindAnyObjectByType<ProgressManager>();
        characterController = FindAnyObjectByType<CharacterControllerDev>();

        splashScreen.gameObject.SetActive(false);
        splashScreen.onClick.AddListener(OnSplashScreenClick);

        if (characterController != null)
        {
            characterController.OnCharacterClicked += OnCharacterClicked;
        }
        else
        {
            Debug.LogError("CharacterControllerDev not found in scene!");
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
        if (characterController != null)
        {
            characterController.UpdateSprite(progressManager.CurrentProgress, progressManager.MaxProgress);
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
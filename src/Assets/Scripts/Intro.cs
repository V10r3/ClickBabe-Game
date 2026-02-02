using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class Intro : MonoBehaviour
{

    [Header("Intro Frames")]
    [SerializeField] Sprite[] Frame;
    [SerializeField] GameObject Screen;
    int index = 0;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    // Update is called once per frame
    public void NextFrame()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        Image ButtonImage = Screen.GetComponent<Image>();
        if (index >= Frame.Length)
        {
            SceneManager.LoadScene(currentScene.buildIndex + 1);
        }
        else
        {
            ButtonImage.sprite = Frame[index];
            index++;
        }

        
    }
}

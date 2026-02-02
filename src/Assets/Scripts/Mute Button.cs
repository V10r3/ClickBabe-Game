using UnityEngine;

public class MuteButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] GameObject SpriteUnmuted;
    [SerializeField] GameObject SpriteMuted;

    [SerializeField] AudioSource SFX;
    [SerializeField] AudioSource Music;

    private bool muteStatus = false;

    public void SwapSprite()
    {
        if (muteStatus == true)
        {
            SpriteMuted.SetActive(false);
            SpriteUnmuted.SetActive(true);
            Unmute();
            Debug.Log("Unmuted");
        }
        else
        {
            SpriteMuted.SetActive(true);
            SpriteUnmuted.SetActive(false);
            Mute();
            Debug.Log("Muted");
        }
    }

    public void Mute()
    {
        SFX.mute = true;
        Music.mute = true;
        muteStatus = true;
    }

    public void Unmute()
    {
        SFX.mute = false;
        Music.mute = false;
        muteStatus = false;
    }


}

using UnityEngine;

public class MusicToggle : MonoBehaviour
{
    public AudioSource music;

    public void ToggleMusic()
    {
        music.mute = !music.mute;
    }
}
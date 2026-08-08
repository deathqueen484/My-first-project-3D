using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class QuitGame : MonoBehaviour
{
    public void Quit()
    {
#if UNITY_EDITOR
        // Если запускаем игру внутри Unity
        EditorApplication.isPlaying = false;
#else
        // Если это готовая собранная игра
        Application.Quit();
#endif
    }
}
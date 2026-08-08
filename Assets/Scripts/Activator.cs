using UnityEngine;

public class Activator : MonoBehaviour
{
    public GameObject[] firstGroup;
    public GameObject[] SecondGroup;
    public Activator button;
    public Material normal;
    public Material trannsparent;

    [Header("Audio Settings")]
    public AudioClip pressSound; // Сюда перетаскивайте аудиофайл (.mp3 / .wav)
    public AudioSource audioSource; // По желанию: ссылка на AudioSource (если пусто, создаст звук в 3D-позиции)

    private void Start()
    {
        // Если AudioSource не назначен вручную в Инспекторе, ищем его на объекте кнопки
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Cube") || other.CompareTag("Player"))
        {
            foreach (GameObject first in firstGroup)
            {
                first.GetComponent<Renderer>().material = normal;
                first.GetComponent<Collider>().isTrigger = false;
            }
            foreach (GameObject second in SecondGroup)
            {
                second.GetComponent<Renderer>().material = trannsparent;
                second.GetComponent<Collider>().isTrigger = true;
            }
            GetComponent<Renderer>().material = trannsparent;
            button.GetComponent<Renderer>().material = normal;

            // Воспроизведение звука при нажатии
            if (pressSound != null)
            {
                if (audioSource != null)
                {
                    audioSource.PlayOneShot(pressSound);
                }
                else
                {
                    // Запасной вариант: проиграет звук прямо в точке нахождения кнопки
                    AudioSource.PlayClipAtPoint(pressSound, transform.position);
                }
            }
        }
    }
}

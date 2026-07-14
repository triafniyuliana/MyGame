using UnityEngine;

public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance;

    [Header("Click Sound")]
    public AudioClip clickSound;
    [Range(0f, 1f)] public float volume = 1f;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            transform.SetParent(null); // wajib: lepas dari parent GameFPS dulu supaya jadi root
            DontDestroyOnLoad(gameObject); // opsional: tetap ada walau pindah scene
        }
        else
        {
            Destroy(gameObject);
            return; // penting: hentikan Awake supaya gak lanjut setup audioSource di object yang bakal dihancurkan
        }

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    public void PlayClick()
    {
        if (clickSound != null)
            audioSource.PlayOneShot(clickSound, volume);
    }
}
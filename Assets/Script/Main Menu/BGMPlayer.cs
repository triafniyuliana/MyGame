using UnityEngine;

public class BGMPlayer : MonoBehaviour
{
    private AudioSource audioSource;
    private const string VolumeKey = "BGMVolume";

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        // Terapkan volume tersimpan SEJAK AWAL, sebelum masuk Settings
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        audioSource.volume = savedVolume;
    }
}
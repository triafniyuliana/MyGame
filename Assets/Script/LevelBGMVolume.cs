using UnityEngine;

public class LevelBGMVolume : MonoBehaviour
{
    private AudioSource bgmSource;
    private const string VolumeKey = "BGMVolume"; // harus SAMA PERSIS dengan key di SettingsManager

    private void Awake()
    {
        bgmSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        // Ambil volume yang disimpan dari Main Menu, default 1 kalau belum pernah di-set
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);
        bgmSource.volume = savedVolume;

        Debug.Log("Volume BGM di-load: " + savedVolume);
    }
}
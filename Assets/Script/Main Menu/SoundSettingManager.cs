using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [Header("Reference")]
    public Slider volumeSlider;      // drag Slider dari GameObject "Sound"
    public AudioSource bgmSource;    // drag AudioSource dari "BGM Player"

    [Header("Panel Reference")]
    public GameObject settingPanel;  // drag GameObject "Setting"
    public GameObject mainMenuPanel; // drag GameObject "MainMenu"

    private const string VolumeKey = "BGMVolume";

    private void Start()
    {
        // Ambil volume tersimpan, default 1 (full) kalau belum pernah disimpan
        float savedVolume = PlayerPrefs.GetFloat(VolumeKey, 1f);

        volumeSlider.value = savedVolume;
        if (bgmSource != null)
            bgmSource.volume = savedVolume;

        // Pasang listener supaya slider langsung update volume real-time saat digeser
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    private void OnVolumeChanged(float value)
    {
        if (bgmSource != null)
            bgmSource.volume = value;
    }

    // Dipanggil dari tombol BtnSave
    public void SaveSettings()
    {
        PlayerPrefs.SetFloat(VolumeKey, volumeSlider.value);
        PlayerPrefs.Save();

        // Kembali ke halaman awal (Main Menu)
        settingPanel.SetActive(false);
        mainMenuPanel.SetActive(true);

        Debug.Log("Settings disimpan, volume: " + volumeSlider.value);
    }
}
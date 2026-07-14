using UnityEngine;
using UnityEngine.UI;

public class RunToggle : MonoBehaviour
{
    public static bool isRunning = false;

    [Header("Reference")]
    public Image btnRunImage;       // drag komponen Image dari BtnRun (opsional, buat efek warna)
    public Color activeColor = Color.green;
    public Color inactiveColor = Color.white;

    public void ToggleRun()
    {
        isRunning = !isRunning;

        if (btnRunImage != null)
            btnRunImage.color = isRunning ? activeColor : inactiveColor;

        Debug.Log("Running: " + isRunning);
    }
}
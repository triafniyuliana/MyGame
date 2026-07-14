using UnityEngine;

public class PlayButtonHandler : MonoBehaviour
{
    [SerializeField] private GameObject levelSelectPanel; // panel "Level" di hierarchy kamu

    public void OnPlayClicked()
    {
        levelSelectPanel.SetActive(true);
    }
}
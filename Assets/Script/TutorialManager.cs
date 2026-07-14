using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [Header("Reference")]
    public GameObject tutorialPanel;

    private const string TutorialKey = "HasSeenTutorial";

    private void Start()
    {
        bool hasSeenTutorial = PlayerPrefs.GetInt(TutorialKey, 0) == 1;

        if (tutorialPanel != null)
            tutorialPanel.SetActive(!hasSeenTutorial);
    }

    public void CloseTutorial()
    {
        if (tutorialPanel != null)
            tutorialPanel.SetActive(false);

        PlayerPrefs.SetInt(TutorialKey, 1);
        PlayerPrefs.Save();
    }
}
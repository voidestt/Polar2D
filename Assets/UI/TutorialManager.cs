using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class TutorialManager : MonoBehaviour
{

    public List<GameObject> tutorialSteps = new List<GameObject>();

    public Button screenClickButton; 

    private int currentStepIndex = -1;

    void Start()
    {
        if (screenClickButton != null)
        {
            screenClickButton.onClick.AddListener(OnScreenClicked);
        }

        foreach (var step in tutorialSteps)
        {
            if (step != null) step.SetActive(false);
        }

        ShowNextStep();
    }

    private void OnScreenClicked()
    {
        ShowNextStep();
    }

    private void ShowNextStep()
    {
        if (currentStepIndex >= 0 && currentStepIndex < tutorialSteps.Count)
        {
            if (tutorialSteps[currentStepIndex] != null)
            {
                tutorialSteps[currentStepIndex].SetActive(false);
            }
        }

        currentStepIndex++;

        if (currentStepIndex >= tutorialSteps.Count)
        {
            EndTutorial();
            return;
        }

        if (tutorialSteps[currentStepIndex] != null)
        {
            tutorialSteps[currentStepIndex].SetActive(true);
        }
    }

    private void EndTutorial()
    {
        Debug.Log("Обучение завершено!");
        
        if (screenClickButton != null)
        {
            screenClickButton.gameObject.SetActive(false);
        }
    }
}
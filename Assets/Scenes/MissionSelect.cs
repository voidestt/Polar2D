using UnityEngine;

public class MissionSelect : MonoBehaviour
{
    public int LevelSelect;
    public ScaneManager scaneManager;

    public void SelectLevelOne()
    {
        LevelSelect = 1;
    }
    public void SelectLevelTwo()
    {
        LevelSelect = 2;
    }
    public void SelectLevelThree()
    {
        LevelSelect = 3;
    }
    public void SelectLevelFour()
    {
        LevelSelect = 4;
    }
    public void SelectLevelFive()
    {
        LevelSelect = 5;
    }

    public void StartMission()
    {
        switch(LevelSelect)
        {
            case 1:
                scaneManager.LoadSceneSampleScene();
            break;
            case 2:
                scaneManager.LoadSceneLevelTwo();
            break;
            case 3:
                scaneManager.LoadSceneLevelThree();
            break;
            case 4:
                scaneManager.LoadSceneLevelFour();
            break;
            case 5:
                scaneManager.LoadSceneLevelFive();
            break;
        }
    }
}

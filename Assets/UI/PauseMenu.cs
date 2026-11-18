using UnityEngine;
public class PauseMenu : MonoBehaviour
{
    public GameObject PauseModal;
    public void ShowPauseModal()
    {
        PauseModal.SetActive(true);
    }
    public void HidePauseModal()
    {
        PauseModal.SetActive(false);
    }
}

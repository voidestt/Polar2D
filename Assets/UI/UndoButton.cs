using UnityEngine;
using UnityEngine.UI;
using TMPro;

[RequireComponent(typeof(Button))]
public class UndoButton : MonoBehaviour
{
    [Header("Ссылки")]
    public GridManager gridManager;
    public TMP_Text undoText; 

    [Header("Настройки отмен")]
    public int maxUndos = 3;
    private int currentUndos;

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClickButton);
        currentUndos = maxUndos;
    }

    void Start()
    {
        UpdateUI();
    }

    private void OnClickButton()
    {
        if (gridManager != null)
        {
            
            if (currentUndos > 0)
            {
                
                bool success = gridManager.UndoMove();

                
                if (success) 
                {
                    currentUndos--;
                    UpdateUI();
                }
            }
        }
        else
        {
            Debug.LogError("В скрипте UndoButton не назначен GridManager!");
        }
    }

    private void UpdateUI()
    {
        if (undoText != null)
        {
            undoText.text = $"{currentUndos}";
        }

        if (button != null)
        {
            button.interactable = (currentUndos > 0);
        }
    }
}
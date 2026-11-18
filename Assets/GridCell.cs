using UnityEngine;
using UnityEngine.UI;

public enum CellType 
{ 
    Normal, 
    Sample, 
    Station, 
    Exit, 
    DeepSnow 
}

[RequireComponent(typeof(Image))]
public class GridCell : MonoBehaviour
{
    public int col;
    public int row;

    public bool isWalkable = true;
    public int energyCost = 1; 
    public CellType cellType = CellType.Normal;
    
    [Header("Спрайты")]
    public Sprite sampleSprite; 
    public Sprite meltedSnowSprite; 

    public GridManager manager;

    [HideInInspector] public bool isSelected = false;
    [HideInInspector] public bool isUsed = false; 
    [HideInInspector] public bool isHighlighted = false;
    [HideInInspector] public bool isMelted = false; 

    private Image image;
    private Button button;
    private Image highlightOverlay;

    public Vector2Int Pos => new Vector2Int(col, row);

    void Awake()
    {
        image = GetComponent<Image>();
        button = GetComponent<Button>();

        if (button != null) 
        {
            button.onClick.AddListener(OnCellClicked);
            button.transition = Selectable.Transition.None; 
        }

        CreateOverlay();
        ForceClear();
    }

    private void CreateOverlay()
    {
        GameObject overlayObj = new GameObject("HighlightOverlay");
        overlayObj.transform.SetParent(this.transform, false);
        overlayObj.transform.SetAsLastSibling(); 

        highlightOverlay = overlayObj.AddComponent<Image>();
        highlightOverlay.color = new Color(0f, 1f, 0f, 0.4f); 
        highlightOverlay.raycastTarget = false; 

        RectTransform rt = overlayObj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        highlightOverlay.gameObject.SetActive(false);
    }

    public void OnCellClicked()
    {
        if (manager != null) manager.OnCellClicked(this);
    }

    public void SetSelected(bool selected) { isSelected = selected; UpdateVisuals(); }
    public void SetHighlight(bool on) { isHighlighted = on; UpdateVisuals(); }
    public void ForceClear() { isSelected = false; isHighlighted = false; UpdateVisuals(); }

    public void MeltSnow(Sprite newSprite)
    {
        cellType = CellType.Normal;
        isWalkable = true;
        energyCost = 1; 
        isMelted = true;

        if (newSprite != null && image != null)
        {
            image.sprite = newSprite;
            image.type = Image.Type.Simple;
        }

        ForceClear();
    }

    private void UpdateVisuals()
    {
        if (image != null)
        {
            if (isSelected) 
                image.color = new Color(1f, 1f, 1f, 0.5f); 
            else if (cellType == CellType.Sample && isUsed) 
                image.color = Color.white; 
            else if (cellType == CellType.DeepSnow || isMelted)
                image.color = Color.white; 
            else 
                image.color = new Color(1f, 1f, 1f, 0f); 
        }

        if (highlightOverlay != null)
        {
            highlightOverlay.gameObject.SetActive(isHighlighted);
        }
    }

    public void ChangeSprite(Sprite newSprite)
    {
        if (image == null || newSprite == null) return;
        image.sprite = newSprite;
        image.type = Image.Type.Simple; 
        UpdateVisuals();
    }
}
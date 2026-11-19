using UnityEngine;
using UnityEngine.UI;

public enum CellType 
{ 
    Normal, 
    Sample, 
    Station, 
    Exit, 
    DeepSnow,
    ThinIce // <-- Новый тип
}

[RequireComponent(typeof(Image))]
public class GridCell : MonoBehaviour
{
    [Header("Координаты")]
    public int col;
    public int row;

    [Header("Свойства клетки")]
    public bool isWalkable = true;
    public int energyCost = 1; 
    public CellType cellType = CellType.Normal;
    
    [Header("Спрайты (Обычные)")]
    public Sprite sampleSprite; 
    public Sprite meltedSnowSprite; 

    [Header("Спрайты (Тонкий лед)")]
    public Sprite iceNormalSprite;  // Целый лед (до входа)
    public Sprite iceCrackedSprite; // Треснувший лед (когда на нем стоят)
    public Sprite iceBrokenSprite;  // Сломанный лед (после выхода)

    [Header("Ссылка на менеджер")]
    public GridManager manager;

    [HideInInspector] public bool isSelected = false;
    [HideInInspector] public bool isUsed = false; 
    [HideInInspector] public bool isHighlighted = false;
    [HideInInspector] public bool isMelted = false; 
    [HideInInspector] public bool isIceBroken = false; // <-- Флаг: сломан ли лед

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

    // --- МЕТОДЫ ДЛЯ ТОНКОГО ЛЬДА ---

    // Игрок встал на лед
    public void StepOnIce()
    {
        if (iceCrackedSprite != null)
            image.sprite = iceCrackedSprite;
    }

    // Игрок сошел со льда
    public void BreakIce()
    {
        isIceBroken = true;
        isWalkable = false;
        cellType = CellType.Normal; // Тип меняем на обычный (чтобы горелка не плавила), но проходимость false
        
        if (iceBrokenSprite != null)
            image.sprite = iceBrokenSprite;

        UpdateVisuals();
    }

    private void UpdateVisuals()
    {
        if (image != null)
        {
            if (isSelected) 
                image.color = new Color(1f, 1f, 1f, 0.5f);
            else if (cellType == CellType.Sample && isUsed) 
                image.color = Color.white; 
            else if (cellType == CellType.DeepSnow || isMelted || cellType == CellType.ThinIce || isIceBroken)
                image.color = Color.white; // Лед и снег всегда видимые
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
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform player;
    public GridCell[,] cells;

    [Header("UI (TextMeshPro)")]
    public TMP_Text energyText;
    public TMP_Text sampleText; 
    public TMP_Text stationText; 
    public TMP_Text logText; 

    [Header("Настройки UI")]
    public Color normalEnergyColor = Color.yellow; 

    [Header("Стартовая позиция игрока (col, row)")]
    public Vector2Int playerStart = new Vector2Int(0, 0);

    [Header("Размер поля")]
    public int width  = 8;
    public int height = 8;

    [Header("Энергия")]
    public int maxEnergy = 10;
    public int currentEnergy;

    [Header("Цели (Квест)")]
    public int totalSamples = 3;   
    public int totalStations = 2;  
    public GameObject winObject;   
    public GameObject errorObject; 

    private int samplesCollected = 0;
    private int stationsVisited = 0;

    private Vector2Int playerPos;
    private GridCell selectedCell;
    private bool hasSelection = false;

    private class MoveRecord
    {
        public Vector2Int fromPos;
        public int spentEnergy;
    }
    private Stack<MoveRecord> moveHistory = new Stack<MoveRecord>();

    void Awake()
    {
        cells = new GridCell[width, height];

        var found = FindObjectsByType<GridCell>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var cell in found) 
        {
            if (cell.col >= 0 && cell.col < width && cell.row >= 0 && cell.row < height)
            {
                cells[cell.col, cell.row] = cell;
                cell.manager = this;
            }
        }
        
        currentEnergy = maxEnergy;

        if (winObject != null) winObject.SetActive(false);
        if (errorObject != null) errorObject.SetActive(false); 
    }

    void Start()
    {
        playerPos = playerStart;
        UpdatePlayerPosition(playerPos);
        UpdateUI();
        
        // Если игрок стартует на льду, сразу ломаем его (опционально)
        GridCell startCell = cells[playerPos.x, playerPos.y];
        if (startCell != null && startCell.cellType == CellType.ThinIce)
            startCell.StepOnIce();
    }

    public void OnCellClicked(GridCell clicked)
    {
        if (clicked == null) return;

        if (hasSelection && clicked == selectedCell)
        {
            TryMoveTo(clicked);
            ClearSelection();
            return;
        }

        ClearSelection();

        if (clicked.Pos == playerPos) return;
        if (!clicked.isWalkable) 
        {
            Log("Клетка непроходима!");
            return;
        }
        if (currentEnergy < clicked.energyCost) return;

        selectedCell = clicked;
        selectedCell.SetSelected(true);
        hasSelection = true;
        
        HighlightNeighbors(playerPos); 
    }

    public bool UseHeatCharge()
    {
        bool meltedAny = false;

        Vector2Int[] dirs = {
            new Vector2Int( 0, 0), 
            new Vector2Int( 1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int( 0, 1),
            new Vector2Int( 0,-1)
        };

        foreach (var d in dirs)
        {
            int nx = playerPos.x + d.x;
            int ny = playerPos.y + d.y;

            if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;

            var cell = cells[nx, ny];
            if (cell != null && cell.cellType == CellType.DeepSnow)
            {
                cell.MeltSnow(cell.meltedSnowSprite); 
                meltedAny = true;
            }
        }

        if (meltedAny)
        {
            Log("Снег вокруг растоплен тепловым зарядом!");
            return true; 
        }
        else
        {
            Log("Вокруг нет снега для растопки.");
            return false; 
        }
    }

    public bool UseEnergyModule(int amount)
    {
        if (currentEnergy >= maxEnergy)
        {
            Log("Энергия уже на максимуме!");
            return false; 
        }

        currentEnergy += amount;
        if (currentEnergy > maxEnergy) currentEnergy = maxEnergy;

        UpdateUI();
        Log($"Энергомодуль использован. Восстановлено до {currentEnergy}.");
        return true;
    }

    private void TryMoveTo(GridCell clicked)
    {
        if (!IsValidMove(playerPos, clicked.Pos)) return;
        if (currentEnergy < clicked.energyCost) return;

        MoveRecord record = new MoveRecord();
        record.fromPos = playerPos;
        record.spentEnergy = clicked.energyCost;
        moveHistory.Push(record);

        currentEnergy -= clicked.energyCost;
        
        // === ЛОГИКА ТОНКОГО ЛЬДА (СХОД) ===
        GridCell oldCell = cells[playerPos.x, playerPos.y];
        if (oldCell != null && oldCell.cellType == CellType.ThinIce && !oldCell.isIceBroken)
        {
            oldCell.BreakIce();
        }
        // ==================================

        Vector2Int oldPos = playerPos; 
        playerPos = clicked.Pos;
        
        UpdatePlayerPosition(oldPos); 
        UpdateUI();
        
        // === ЛОГИКА ТОНКОГО ЛЬДА (ВХОД) ===
        if (clicked.cellType == CellType.ThinIce && !clicked.isIceBroken)
        {
            clicked.StepOnIce();
        }
        // ================================

        HandleCellEffect(clicked);
    }

    private void HighlightNeighbors(Vector2Int from)
    {
        Vector2Int[] dirs = {
            new Vector2Int( 1, 0), new Vector2Int(-1, 0),
            new Vector2Int( 0, 1), new Vector2Int( 0,-1)
        };

        foreach (var d in dirs)
        {
            int nx = from.x + d.x;
            int ny = from.y + d.y;

            if (nx < 0 || ny < 0 || nx >= width || ny >= height) continue;

            var n = cells[nx, ny];
            if (n == null) continue;
            if (!n.isWalkable) continue;
            if (currentEnergy < n.energyCost) continue;

            n.SetHighlight(true);
        }
    }

    private void ClearHighlights()
    {
        foreach (var c in cells)
            if (c != null) c.SetHighlight(false);
    }

    private void HandleCellEffect(GridCell cell)
    {
        if (cell.isUsed && cell.cellType != CellType.Exit) return; 

        switch (cell.cellType)
        {
            case CellType.Sample:
                cell.isUsed = true;
                samplesCollected++;
                cell.ChangeSprite(cell.sampleSprite); 
                CheckIfAllCollected(); 
                break;
            case CellType.Station:
                cell.isUsed = true;
                stationsVisited++;
                CheckIfAllCollected(); 
                break;
            case CellType.Exit:
                if (samplesCollected >= totalSamples && stationsVisited >= totalStations)
                {
                    if (winObject != null) winObject.SetActive(true);
                    if (errorObject != null) errorObject.SetActive(false);
                }
                else
                {
                    if (errorObject != null) errorObject.SetActive(true); 
                }
                break;
        }
        UpdateUI();
    }

    private void CheckIfAllCollected()
    {
        if (samplesCollected >= totalSamples && stationsVisited >= totalStations)
        {
            if (errorObject != null && errorObject.activeSelf)
                errorObject.SetActive(false);
        }
    }

    public bool UndoMove()
    {
        if (moveHistory.Count == 0) return false;
        MoveRecord lastMove = moveHistory.Pop();
        
        Vector2Int oldPos = playerPos; 
        playerPos = lastMove.fromPos;  
        
        UpdatePlayerPosition(oldPos); 
        
        currentEnergy += lastMove.spentEnergy;
        if (currentEnergy > maxEnergy) currentEnergy = maxEnergy;
        UpdateUI();
        ClearSelection();
        return true; 
    }

    private void UpdateUI()
    {
        if (energyText != null)
        {
            energyText.text = $"Энергия: {currentEnergy} / {maxEnergy}";
            energyText.color = (currentEnergy <= 2) ? Color.red : normalEnergyColor;
        }
        if (sampleText != null) sampleText.text = $"{samplesCollected}/{totalSamples}";
        if (stationText != null) stationText.text = $"{stationsVisited}/{totalStations}";
    }

    private void Log(string message)
    {
        if (logText != null) logText.text = message;
        Debug.Log(message);
    }

    private bool IsValidMove(Vector2Int from, Vector2Int to)
    {
        int dx = Mathf.Abs(to.x - from.x);
        int dy = Mathf.Abs(to.y - from.y);
        return dx + dy == 1;
    }

    private void UpdatePlayerPosition(Vector2Int fromPos)
    {
        if (player == null) return;
        if (playerPos.x < 0 || playerPos.x >= width || playerPos.y < 0 || playerPos.y >= height) return;

        GridCell target = cells[playerPos.x, playerPos.y];
        if (target != null) 
        {
            player.position = target.transform.position;

            Vector2Int direction = playerPos - fromPos;
            
            if (direction != Vector2Int.zero)
            {
                float angle = 0f;
                if (direction.x > 0) angle = -90f;       
                else if (direction.x < 0) angle = 90f;   
                else if (direction.y > 0) angle = 0f;    
                else if (direction.y < 0) angle = 180f;  

                player.rotation = Quaternion.Euler(0, 0, angle);
            }
        }
    }

    private void ClearSelection()
    {
        if (selectedCell != null) selectedCell.ForceClear();
        selectedCell = null;
        hasSelection = false;
        ClearHighlights(); 
    }
}
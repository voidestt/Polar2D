using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerTools : MonoBehaviour
{
    public Button heatChargeButton;
    public Button energyModuleButton;

    public TMP_Text heatChargeText;
    public TMP_Text energyModuleText;

    public int heatChargesStart = 1;
    public int energyModulesStart = 1;

    private int currentHeatCharges;
    private int currentEnergyModules;
    private GridManager gridManager;

    void Start()
    {
        gridManager = FindObjectOfType<GridManager>();

        currentHeatCharges = heatChargesStart;
        currentEnergyModules = energyModulesStart;

        if (heatChargeButton != null) 
            heatChargeButton.onClick.AddListener(OnHeatChargeClicked);
        
        if (energyModuleButton != null) 
            energyModuleButton.onClick.AddListener(OnEnergyModuleClicked);

        UpdateUI();
    }

    private void OnHeatChargeClicked()
    {
        if (currentHeatCharges <= 0) return;
        if (gridManager == null) return;

        bool success = gridManager.UseHeatCharge();

        if (success)
        {
            currentHeatCharges--;
            UpdateUI();
        }
    }

    private void OnEnergyModuleClicked()
    {
        if (currentEnergyModules <= 0) return;
        if (gridManager == null) return;

        bool success = gridManager.UseEnergyModule(5); 

        if (success)
        {
            currentEnergyModules--;
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        if (heatChargeButton != null)
            heatChargeButton.interactable = (currentHeatCharges > 0);

        if (energyModuleButton != null)
            energyModuleButton.interactable = (currentEnergyModules > 0);

        if (heatChargeText != null)
            heatChargeText.text = $"{currentHeatCharges}";

        if (energyModuleText != null)
            energyModuleText.text = $"{currentEnergyModules}";
    }
}
using TMPro;
using UnityEngine;

public class UnitInfoUI : MonoBehaviour
{
    public TextMeshProUGUI infoText;

    void Update()
    {
        UnitController selectedUnit = SelectionManager.Instance.GetSelectedUnit();

        if (selectedUnit == null)
        {
            infoText.text = "Selected: None\nRole: None\nTask: None";
            return;
        }

        infoText.text =
            "Selected: " + selectedUnit.gameObject.name +
            "\nRole: " + selectedUnit.role +
            "\nTask: " + selectedUnit.currentTask;
    }
}
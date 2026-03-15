using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance;

    public UnitSelection currentSelected;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectUnit(UnitSelection unit)
    {
        if (currentSelected != null)
            currentSelected.SetSelected(false);

        currentSelected = unit;
        currentSelected.SetSelected(true);
    }

    public UnitController GetSelectedUnit()
    {
        if (currentSelected == null) return null;
        return currentSelected.unit;
    }
}
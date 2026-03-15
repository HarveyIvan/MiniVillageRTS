using UnityEngine;

public class UnitSelection : MonoBehaviour
{
    public UnitController unit;
    public GameObject selectionRing;

    private void Awake()
    {
        if (unit == null)
            unit = GetComponent<UnitController>();

        SetSelected(false);
    }

    public void SetSelected(bool selected)
    {
        unit.isSelected = selected;

        if (selectionRing != null)
            selectionRing.SetActive(selected);
    }

    private void OnMouseDown()
    {
        SelectionManager.Instance.SelectUnit(this);
    }
}
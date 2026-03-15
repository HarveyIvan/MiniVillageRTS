using UnityEngine;

public class SelectionRing : MonoBehaviour
{
    [SerializeField] private GameObject ringVisual;

    private void Awake()
    {
        if (ringVisual == null)
            ringVisual = gameObject;

        ringVisual.SetActive(false);
    }

    public void Show()
    {
        ringVisual.SetActive(true);
    }

    public void Hide()
    {
        ringVisual.SetActive(false);
    }

    public void SetVisible(bool visible)
    {
        ringVisual.SetActive(visible);
    }
}
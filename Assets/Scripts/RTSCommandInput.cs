using UnityEngine;

public class RTSCommandInput : MonoBehaviour
{
    public Camera mainCamera;
    public LayerMask clickableMask;

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            CommandManager.Instance.ClearCommand();
        }

        if (Input.GetMouseButtonDown(0))
        {
            HandleLeftClick();
        }
    }

    void HandleLeftClick()
    {
        UnitController selectedUnit = SelectionManager.Instance.GetSelectedUnit();
        if (selectedUnit == null) return;

        if (CommandManager.Instance.activeCommand == CommandType.None) return;

        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 200f, clickableMask))
        {
            switch (CommandManager.Instance.activeCommand)
            {
                case CommandType.Patrol:
                    PatrolRoute route = hit.collider.GetComponent<PatrolRoute>();
                    if (route != null)
                    {
                        selectedUnit.AssignPatrol(route.patrolPoints);
                    }
                    break;

                case CommandType.Mine:
                    if (hit.collider.CompareTag("MineArea"))
                        selectedUnit.AssignSingleTargetTask(UnitTaskType.Mine, hit.collider.transform);
                    break;

                case CommandType.GatherWood:
                    if (hit.collider.CompareTag("WoodArea"))
                        selectedUnit.AssignSingleTargetTask(UnitTaskType.GatherWood, hit.collider.transform);
                    break;

                case CommandType.Guard:
                    if (hit.collider.CompareTag("GuardArea"))
                        selectedUnit.AssignSingleTargetTask(UnitTaskType.Guard, hit.collider.transform);
                    break;

                case CommandType.Sleep:
                    if (hit.collider.CompareTag("SleepArea"))
                        selectedUnit.AssignSingleTargetTask(UnitTaskType.Sleep, hit.collider.transform);
                    break;
            }
        }
    }
}
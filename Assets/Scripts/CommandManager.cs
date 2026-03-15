using UnityEngine;

public class CommandManager : MonoBehaviour
{
    public static CommandManager Instance;

    public CommandType activeCommand = CommandType.None;

    [Header("Cursor Textures")]
    public Texture2D defaultCursor;
    public Texture2D patrolCursor;
    public Texture2D mineCursor;
    public Texture2D woodCursor;
    public Texture2D guardCursor;
    public Texture2D sleepCursor;

    private void Awake()
    {
        Instance = this;
        UpdateCursor();
    }

    public void SetCommand(CommandType command)
    {
        activeCommand = command;
        UpdateCursor();
    }

    public void SetPatrolCommand() => SetCommand(CommandType.Patrol);
    public void SetMineCommand() => SetCommand(CommandType.Mine);
    public void SetGatherWoodCommand() => SetCommand(CommandType.GatherWood);
    public void SetGuardCommand() => SetCommand(CommandType.Guard);
    public void SetSleepCommand() => SetCommand(CommandType.Sleep);

    public void ClearCommand()
    {
        activeCommand = CommandType.None;
        UpdateCursor();
    }

    void UpdateCursor()
    {
        Texture2D chosen = defaultCursor;

        switch (activeCommand)
        {
            case CommandType.Patrol:
                chosen = patrolCursor;
                break;
            case CommandType.Mine:
                chosen = mineCursor;
                break;
            case CommandType.GatherWood:
                chosen = woodCursor;
                break;
            case CommandType.Guard:
                chosen = guardCursor;
                break;
            case CommandType.Sleep:
                chosen = sleepCursor;
                break;
        }

        Cursor.SetCursor(chosen, Vector2.zero, CursorMode.Auto);
    }
}
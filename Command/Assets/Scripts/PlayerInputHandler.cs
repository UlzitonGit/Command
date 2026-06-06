using UnityEngine;

public class PlayerInputHandler : MonoBehaviour
{
    [SerializeField] private GameObject _prefabToSpawn;
    [SerializeField] private CharacterMovement _characterMovement;
    [SerializeField] private CommandInvoker _invoker;

    private ICommand _spawnCommand;
    private ICommand _moveCommand;

    private void Start()
    {
        _spawnCommand = new SpawnCommand(_prefabToSpawn);
        _moveCommand = new CharacterMoveCommand(_characterMovement);
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Vector2 clickPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            _invoker.AddPendingCommand(_spawnCommand, clickPos);
        }
        if (Input.GetMouseButtonDown(0))
        {
            Vector2 clickPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            _invoker.AddPendingCommand(_moveCommand, clickPos);
        }
        
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            _invoker.ExecutePendingCommands();
        }
        
        if (Input.GetMouseButtonDown(2))
        {
            _invoker.Undo();
        }
    }
}

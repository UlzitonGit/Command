using System.Collections.Generic;
using UnityEngine;

public class CommandInvoker : MonoBehaviour
{
    private const int MAX_HISTORY_SIZE = 5;
    
    private Stack<ICommand> _commandHistory = new Stack<ICommand>();
    private Queue<ICommand> _pendingCommands = new Queue<ICommand>();
    private Queue<Vector2> _pendingPositions = new Queue<Vector2>();

    public void AddPendingCommand(ICommand command, Vector2 position)
    {
        _pendingCommands.Enqueue(command);
        _pendingPositions.Enqueue(position);
    }

    public void ExecutePendingCommands()
    {
        
        while (_pendingCommands.Count > 0)
        {
            var cmd = _pendingCommands.Dequeue();
            var pos = _pendingPositions.Dequeue();
            cmd.Execute(pos);
            
            _commandHistory.Push(cmd);

            if (_commandHistory.Count > MAX_HISTORY_SIZE)
            {
                var temp = new Stack<ICommand>();
                for (int i = 0; i < MAX_HISTORY_SIZE; i++)
                {
                    if (_commandHistory.Count > 0)
                        temp.Push(_commandHistory.Pop());
                }
                _commandHistory.Clear();
                while (temp.Count > 0)
                    _commandHistory.Push(temp.Pop());
            }
        }
    }

    public void Undo()
    {
        if (_commandHistory.Count == 0)
        {
            return;
        }

        var lastCommand = _commandHistory.Pop();
        lastCommand.Undo();
    }
    
    public void ClearPendingCommands()
    {
        _pendingCommands.Clear();
        _pendingPositions.Clear();
    }
}
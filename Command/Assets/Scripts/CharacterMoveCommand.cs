using UnityEngine;

public class CharacterMoveCommand : ICommand
{
    private readonly CharacterMovement _character;
    private Vector2 _previousPosition;
    private Vector2 _newPosition;

    public CharacterMoveCommand(CharacterMovement character)
    {
        _character = character;
    }

    public void Execute(Vector2 position)
    {
        _previousPosition = _character.transform.position;
        _newPosition = position;
        _character.AddMoveTarget(position);
    }

    public void Undo()
    {
        _character.ClearMoveQueue(); 
        _character.MoveTo(_previousPosition);
    }
}

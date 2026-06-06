using UnityEngine;

public class SpawnCommand : ICommand
{
    private readonly GameObject _prefab;
    private GameObject _lastSpawned;

    public SpawnCommand(GameObject prefab)
    {
        _prefab = prefab;
    }

    public void Execute(Vector2 position)
    {
        _lastSpawned = Object.Instantiate(_prefab, position, Quaternion.identity);
    }

    public void Undo()
    {
        if (_lastSpawned != null)
        {
            Object.Destroy(_lastSpawned);
        }
    }
}

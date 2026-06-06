using System.Collections.Generic;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    private Queue<Vector2> _moveQueue = new Queue<Vector2>();
    private Vector2 _currentTarget;
    private bool _isMoving = false;

    private void Update()
    {
        if (_isMoving)
        {
            transform.position = Vector2.MoveTowards(transform.position, _currentTarget, _speed * Time.deltaTime);
            
            if (Vector2.Distance(transform.position, _currentTarget) < 0.01f)
            {
                transform.position = _currentTarget;
                _isMoving = false;
                
                if (_moveQueue.Count > 0)
                {
                    _currentTarget = _moveQueue.Dequeue();
                    _isMoving = true;
                }
            }
        }
    }

    public void AddMoveTarget(Vector2 target)
    {
        if (!_isMoving)
        {
            _currentTarget = target;
            _isMoving = true;
        }
        else
        {
   
            _moveQueue.Enqueue(target);
        }
    }

    public void MoveTo(Vector2 target)
    {
        _moveQueue.Clear();
        _currentTarget = target;
        _isMoving = true;
    }
    
    public void ClearMoveQueue()
    {
        _moveQueue.Clear();
    }
}


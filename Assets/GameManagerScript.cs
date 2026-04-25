using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject _ball;
    [SerializeField] private GameObject _ballPrefab;
    [SerializeField] private EnemyMovement _enemyScript;

    void Start()
    {
        _enemyScript.Init(_ball);
    }

    public void RestartGame()
    {
        Destroy(_ball);
        _ball = Instantiate(_ballPrefab);
        
        _enemyScript.Init(_ball);
    }
}

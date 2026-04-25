using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private GameObject _ball;
    [SerializeField] float _speed;

    public void Init(GameObject ball)
    {
        _ball = ball;
        Debug.Log("Call Init");
    }

    // Update is called once per frame
    void Update()
    {
        if (_ball == null) return;

        float ballY = _ball.transform.position.y;
        float newY = Mathf.Lerp(transform.position.y, ballY, _speed * Time.deltaTime);
        transform.position = 
        new Vector3
        (transform.position.x, newY ,transform.position.z);
    }
}

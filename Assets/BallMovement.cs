using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallMovement : MonoBehaviour
{
    private Vector3 _dir;
    [SerializeField] float _vel;
    
    // Start is called before the first frame update
    void Start()
    {
        _dir = new Vector3(_vel * Time.deltaTime, _vel * Time.deltaTime,0);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += _dir;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        ContactPoint2D contact = collision.contacts[0];

        _dir = Vector3.Reflect(_dir, contact.normal);
    }

}
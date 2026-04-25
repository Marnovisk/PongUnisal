using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    private float _ver;
    [SerializeField] private float _speed;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _ver = Input.GetAxis("Vertical") * _speed * Time.deltaTime;


        transform.position += new Vector3(0, _ver, 0);
    }
}

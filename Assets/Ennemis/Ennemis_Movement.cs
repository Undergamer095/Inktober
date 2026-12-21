using System;
using UnityEngine;

public class Ennemis_Movement : MonoBehaviour
{
    [SerializeField] Transform _A;
    [SerializeField] Transform _B;
    [SerializeField] float _Speed;
    Vector3 _target;
    void Start()
    {
        if(_A != null &&  _B != null) _target = _A.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 maPosition = transform.position;
        transform.position = Vector3.MoveTowards(transform.position, _target, _Speed*Time.deltaTime );
        if (Vector3.Distance(maPosition, _target) < 0.5f)
        {
            _target = _target == _A.position ? _B.position : _A.position;
        }
    }
}

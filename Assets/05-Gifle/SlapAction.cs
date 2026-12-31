using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class SlapAction : MonoBehaviour
{
    [SerializeField] InputActionReference _slapAction;
    [SerializeField] LayerMask _enemiLayer;
    [SerializeField] float _cooldown;
    [SerializeField] float _hitRange;
    [SerializeField] float _forceRange;
    [SerializeField] private int _damage;
    private float _nextSlapTime = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _slapAction.action.performed += StartSlapAction;
    }
    private void OnDestroy()
    {
        _slapAction.action.performed -= StartSlapAction;
    }
    private void OnEnable()
    {
        _slapAction.action.Enable();
    }

    private void StartSlapAction(InputAction.CallbackContext context)
    {
        //Debug.Log("Slap triggered");
        if (Time.time < _nextSlapTime) return;
        _nextSlapTime = Time.time + _cooldown;
        Collider2D[] _hits = Physics2D.OverlapCircleAll(transform.position, _hitRange, _enemiLayer);
        //Debug.Log(_hits.Length);
        foreach (Collider2D _hit in _hits)
        {
            EnnemisBrain brain = _hit.transform.root.GetComponentInChildren<EnnemisBrain>();
            Ennemis_Movement movement = _hit.transform.root.GetComponentInChildren<Ennemis_Movement>();
            if(brain != null && movement != null)
            {
                Vector3 direction = (_hit.transform.position - transform.position).normalized;
                brain.ModifyLife(-_damage);
                movement.ApplyKnockback(direction,_forceRange);
                EnemyPanic panic = _hit.transform.root.GetComponentInChildren<EnemyPanic>();
                if (panic != null)
                {
                    panic.StartPanic(transform.position);
                }
                StinkCloud stinkCloud = _hit.transform.root.GetComponentInChildren<StinkCloud>();
                if(stinkCloud != null)
                {
                    stinkCloud.StartStinkCloud();
                }
                PlayerConfusion playerConfusion = _hit.transform.root.GetComponentInChildren<PlayerConfusion>();
                if(playerConfusion != null)
                {
                    playerConfusion.ApplyConfusion();
                }
            }
        }
    }
}

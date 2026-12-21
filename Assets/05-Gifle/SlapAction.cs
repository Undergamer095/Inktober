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
        if (Time.time < _nextSlapTime) return;
        _nextSlapTime = Time.deltaTime + _cooldown;
        Collider2D[] _hits = Physics2D.OverlapCircleAll(transform.position, _hitRange, _enemiLayer);
        foreach (Collider2D _hit in _hits)
        {
            EntityBrain brain = _hit.transform.root.GetComponentInChildren<EntityBrain>();
            EntityMovement movement = _hit.GetComponentInParent<EntityMovement>();
            if(brain != null && movement != null)
            {
                Vector2 direction = (_hit.transform.position - transform.position).normalized;
                brain.ModifyLife(-_damage);
                movement.ApplyKnockback(direction,_forceRange);
            }
        }
    }

}

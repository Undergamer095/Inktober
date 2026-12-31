using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class EntityBrain : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _playerRenderer;
    [SerializeField] InputActionReference _dirJoystick;
    [SerializeField] InputActionReference _jumpSpace;
    [SerializeField] MiniatureController _miniatureController;
    [SerializeField] EntityMovement _entityMovement;
    [SerializeField] PlayerConfusion _confusion;
    [SerializeField] private int _life = 100;
    private int _maxlife = 200;
    public int MaxLife => _maxlife;
    public int Life => _life;

    private bool _isInvicible;
    public bool IsInvicible => _isInvicible;
    private Coroutine _boostCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _dirJoystick.action.started += OnMoveUpdate;
        _dirJoystick.action.performed += OnMoveUpdate;
        _dirJoystick.action.canceled += OnMoveStop;
        _jumpSpace.action.performed += OnJumpUpdate;
        _maxlife = Mathf.Clamp(_maxlife, 0, 200);
    }



    private void OnDestroy()
    {
        _dirJoystick.action.started -= OnMoveUpdate;
        _dirJoystick.action.performed -= OnMoveUpdate;
        _dirJoystick.action.canceled -= OnMoveStop;
        _jumpSpace.action.performed -= OnJumpUpdate;
    }
    private void OnEnable()
    {
        _dirJoystick.action.Enable();
        _jumpSpace.action.Enable();
    }
    private void OnJumpUpdate(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        _entityMovement.Jump();
    }

    void OnMoveUpdate(InputAction.CallbackContext obj)
    {
        Vector2 direction = obj.ReadValue<Vector2>();
        if(_confusion!= null && _confusion.IsConfused)
        {
            direction.x = -direction.x;
        }
        _entityMovement.UpdateDirection(direction);
    }

    void OnMoveStop(InputAction.CallbackContext obj)
    {
        _entityMovement.UpdateDirection(Vector2.zero);
    }

    public void ModifyLife(int amount)
    {
        if (_isInvicible && amount < 0) return;
        _life += amount;
        _life = Mathf.Clamp(_life, 0, _maxlife);
    }
    public void SetMaxLife()
    {
        if (_miniatureController.IsMiniature)
        {
            _maxlife = 100;
            return;
        }
        _maxlife = 200;
    }
    public void ActivateStartBoost(float duration , float speedMultiplier)
    {
        if (_boostCoroutine != null)
        {
            StopCoroutine(_boostCoroutine);
        }
        _boostCoroutine = StartCoroutine(StartBoostRoutine(duration, speedMultiplier));
    }
    IEnumerator StartBoostRoutine(float duration, float multiplier)
    {
        _isInvicible = true;
        _entityMovement.SetSpeedMultiplier(multiplier);
        float timer = 0f;
        while(timer < duration)
        {
            timer += Time.deltaTime;
            float hue = Mathf.Repeat(timer * 2f, 1f);
            if(_playerRenderer != null)
            {
                if (!_entityMovement.isKnockedBack)
                {
                    _playerRenderer.color = Color.HSVToRGB(hue, 0.8f, 1f);
                }
            }
            yield return null;
        }
        _isInvicible = false;
        _entityMovement.SetSpeedMultiplier(1f);
        if(_playerRenderer != null){
            _playerRenderer.color = Color.white;
        }
        _boostCoroutine = null;
    }
    private void Update()
    {
        //Debug.Log(_life);
        if(_life <= 0) {
            Destroy(gameObject);
        }
    }
}

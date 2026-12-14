using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniatureController : MonoBehaviour
{
    [SerializeField] EntityBrain _entityBrain;
    [SerializeField] InputActionReference _useMiniature;
    [SerializeField] SpriteRenderer _playerSprite;
    [SerializeField] Vector3 _playerScale = new Vector3(0.2f, 0.2f,0.2f);
    [SerializeField] float _duration = 5f;
    Coroutine _coroutineMiniature;
    bool _isMiniature = false;
    public bool IsMiniature => _isMiniature;

    private void OnEnable()
    {
        _useMiniature.action.Enable();
    }
    void Start()
    {
        _useMiniature.action.started += ActivateCoroutineMiniature;
        _useMiniature.action.canceled += StopCoroutineMiniature;

    }
    private void OnDestroy()
    {
        _useMiniature.action.started -= ActivateCoroutineMiniature;
        _useMiniature.action.canceled -= StopCoroutineMiniature;
    }
    void ActivateCoroutineMiniature(InputAction.CallbackContext context)
    {
        if (_coroutineMiniature != null)
        {
            StopCoroutine(_coroutineMiniature);
        }
        _coroutineMiniature = StartCoroutine(CoroutineMiniature(_playerScale, _duration));
    }

    void StopCoroutineMiniature(InputAction.CallbackContext context) {
        if (_coroutineMiniature != null)
        {
            StopCoroutine(_coroutineMiniature);
        }
    }

    IEnumerator CoroutineMiniature(Vector3 Scale , float duration)
    {
        _isMiniature = true;
        float timer = 0f;
        Vector3 startScale = transform.localScale;
        int halfLife = _entityBrain.Life / 2;
        if (_isMiniature)
        {
            _entityBrain.ModifyLife(-(halfLife));
            _entityBrain.SetMaxLife();
        }
        while (timer < duration)
        {
            timer += Time.deltaTime;
            float t = timer / duration;
            transform.localScale = Vector3.Lerp(startScale,Scale, t);
            yield return null;
        }
        _entityBrain.ModifyLife(halfLife);
        _entityBrain.SetMaxLife();
        _isMiniature = false;
        _playerSprite.transform.localScale = startScale;
        transform.localScale = startScale;
        _coroutineMiniature = null;
        
    }
}

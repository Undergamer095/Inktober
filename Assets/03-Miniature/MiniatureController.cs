using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MiniatureController : MonoBehaviour
{
    [SerializeField] EntityBrain _entityBrain;
    [SerializeField] InputActionReference _useMiniature;
    [SerializeField] SpriteRenderer _playerSprite;
    [SerializeField] Vector3 _playerScale = new Vector3(0.2f, 0.2f,0.2f);
    [SerializeField] float _duration = 3f;
    bool _isMiniature = false;
    public bool IsMiniature => _isMiniature;
    int halflife;
    Vector3 startScale;
    Coroutine _coroutine;

    private void OnEnable()
    {
        _useMiniature.action.Enable();
    }
    private void Awake()
    {
        startScale = transform.localScale;
        halflife = _entityBrain.Life / 2;
    }
    void Start()
    {
        _useMiniature.action.started += ActivateCoroutineMiniature;

    }
    private void OnDestroy()
    {
        _useMiniature.action.started -= ActivateCoroutineMiniature;
    }
    void EndMiniature()
    {
        _entityBrain.ModifyLife(halflife);
        _entityBrain.SetMaxLife();
        _isMiniature = false;
        _playerSprite.transform.localScale = startScale;
        transform.localScale = startScale;
        StopCoroutine(ScaleRoutine());
    }
    void ActivateCoroutineMiniature(InputAction.CallbackContext context)
    {
        if (transform.localScale != _playerScale && transform.localScale != startScale) return;
        if (_isMiniature)
        {
            EndMiniature();
        }
        else
        {
            StartMiniature();
        }
    }
     void StartMiniature()
    {
        _isMiniature = true;
        _entityBrain.ModifyLife(-(halflife));
        _entityBrain.SetMaxLife();
        transform.localScale = _playerScale;
        _coroutine = StartCoroutine(ScaleRoutine());
    }

    IEnumerator ScaleRoutine()
    {
        float timer = 0f;
        while(timer < _duration)
        {
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(startScale,_playerScale, timer/_duration);
            yield return null;
        }
        timer = 0f;
        _coroutine = null;
        
    }
}
using System.Collections;
using System.Runtime.InteropServices;
using UnityEngine;

public class Ennemis_Movement : MonoBehaviour
{
    private enum State{
        Patrol,
        Windup,
        Charge,
        Recover
    }
    [SerializeField] Transform _A;
    [SerializeField] Transform _B;
    [SerializeField] SpriteRenderer _spriteRenderer;
    private Collider2D _collider;
    [SerializeField] Rigidbody2D _rgb2D;
    [SerializeField] float _Speed;
    [SerializeField] float _speedJump = 10f;
    [SerializeField] float _force = 5f;
    [SerializeField] float _detectionRange = 0.8f;
    [SerializeField] float _hitboxRangeCharge = 5f;
    [SerializeField] float _detectionSautRange = 1f;
    [Header("Player")]
    [SerializeField] GameObject _player;
    private Collider2D[] _playerColliders;

    [SerializeField] bool _isBelier;
    Rigidbody2D _rgb2DPlayer;
    [SerializeField] private int _damageCharge;
    private Vector3 RendererPos => _spriteRenderer.bounds.center;
    float timer = 0f;
    Vector3 _target;
    bool _isKnockedBack = false;
    [Header("Saut")]
    RamShockwave _ramShockwave;
    bool _isGrounded;
    [SerializeField] float _jumpCooldown = 2f;
    private bool _wasGrounded = true;
    private float _nextJumpTime;

    [Header("Charge")]
    private Vector3 _chargeDirection;
    private State _state;
    
    LineRenderer lineRenderer;
    private Coroutine _chargeAggro;

    void Start()
    {
        _ramShockwave = GetComponentInChildren<RamShockwave>();
        _playerColliders = _player.GetComponentsInChildren<Collider2D>();
        if (_A != null &&  _B != null) _target = _A.position;
        lineRenderer = GetComponent<LineRenderer>();
        _rgb2DPlayer = _player.GetComponent<Rigidbody2D>();
        _collider = GetComponentInChildren<Collider2D>();
        if(lineRenderer != null)
        {
            lineRenderer.useWorldSpace = true;
            lineRenderer.startWidth = 0.2f;
            lineRenderer.endWidth = _hitboxRangeCharge;
            lineRenderer.positionCount = 2;
            lineRenderer.enabled = false;
            lineRenderer.startColor = Color.yellow;
        }
        
    }

    public void ApplyKnockback(Vector3 direction, float force)
    {
        if (_isKnockedBack) return;
        if (_rgb2D != null)
        {
            _rgb2D.AddForce(direction * force, ForceMode2D.Impulse);
            StartCoroutine(KnockBackCoroutine());
        }
    }

    IEnumerator KnockBackCoroutine()
    {
        float timer = 0f;
        _isKnockedBack = true;
        while (timer < 0.2f)
        {
            timer += Time.deltaTime;
            _spriteRenderer.color = Color.red;
            yield return null;
        }
        _isKnockedBack = false;
        _spriteRenderer.color = Color.white;
    }

    private void PatrolStep()
    {
        EnemyPanic panic = GetComponentInChildren<EnemyPanic>();
        if (_isKnockedBack) return;
        if (panic !=null && panic.IsPanicking) return;
        Vector3 maPosition = RendererPos;
        float distPlayer = Vector3.Distance(maPosition, _player.transform.position);

        if (distPlayer > 0.25f && distPlayer < 1.25f) return;

        Vector3 next = Vector3.MoveTowards(maPosition, _target, _Speed * Time.deltaTime);
        transform.position += (next - maPosition);
        if (Vector3.Distance(RendererPos, _target) <= 0.5f)
        {
            _target = _target == _A.position ? _B.position : _A.position;
        }
    }
    private void Aggro()
    {
        if(_player == null || _chargeAggro !=null) return;
        if (_isBelier) return;
        float dist = Vector2.Distance(RendererPos,_player.transform.position);
        Debug.Log(dist);
        if (dist <= _detectionRange)
        {
            _state = State.Windup;
            if (_state == State.Windup)
            {
                _chargeAggro = StartCoroutine(ChargeCoroutine());
            }
        }
    }
    private void Saut()
    {
        if (!_isBelier || !_isGrounded || Time.time < _nextJumpTime) return;
        Vector3 maPositon = RendererPos;
        float distPlayer = Vector3.Distance(maPositon, _player.transform.position);
        if(distPlayer < _detectionSautRange)
        {
            _nextJumpTime = Time.time + _jumpCooldown;
            foreach(Collider2D c in _playerColliders)
            {
                Physics2D.IgnoreCollision(_collider, c, true);
            }
            
            _rgb2D.AddForce(Vector3.up * _speedJump, ForceMode2D.Impulse);
        }
    }
    IEnumerator ChargeCoroutine()
    {
        float timer = 0f;
        float signX = _player.transform.position.x < RendererPos.x ? -1f : 1f;
        Vector3 freezePos = transform.position;
        lineRenderer.enabled = true;
        while(timer < 2)
        {
            if (!_isKnockedBack) transform.position = freezePos;
            else freezePos = transform.position;
            Vector3 lineStart = RendererPos + new Vector3(1.25f, 0, 0);
            if (signX < 0f)
            {
                lineStart = RendererPos + new Vector3(-1.25f,0,0);
            }
            Vector3 lineEnd = lineStart + new Vector3(signX * _hitboxRangeCharge,0f,0f);
            lineRenderer.SetPosition(0,lineStart);
            lineRenderer.SetPosition(1, Vector3.Lerp(lineStart,lineEnd,(timer/1)*4));
            timer += Time.deltaTime;
            _spriteRenderer.color = Color.orange;
            yield return null;
        }
        timer = 0f;
        lineRenderer.enabled= false;
        _spriteRenderer.color = Color.white;
        _state = State.Charge;
        _chargeAggro = null;
    }
  void Update()
    {
        Vector3 feet = new Vector3(_collider.bounds.center.x, _collider.bounds.min.y - 0.05f,0f);
        _isGrounded = Physics2D.Raycast(feet, Vector2.down, _collider.bounds.extents.y + 0.1f);
        if(_isBelier && !_wasGrounded && _isGrounded && _ramShockwave != null)
        {
            Debug.Log("Atterrissage détecté");
            _ramShockwave.ActivateShockWave();
        }
        _wasGrounded = _isGrounded;

        timer += Time.deltaTime;
        if(_state == State.Patrol)
        {
            PatrolStep();
            Aggro();
            Saut();
        }
        if(_state == State.Charge)
        {
            float _signX = _player.transform.position.x < RendererPos.x ? -1f : 1f;
            _chargeDirection = new Vector2(_signX, 0f);
            Collider2D[] _hits = Physics2D.OverlapCircleAll(RendererPos, _hitboxRangeCharge);
            Debug.Log(_hits.Length);
            foreach (Collider2D hit in _hits) {
                EntityMovement movement = hit.GetComponent<EntityMovement>();
                EntityBrain brain = hit.GetComponent<EntityBrain>();
                if (movement != null && brain !=null)
                {
                    movement.ApplyKnockback(_chargeDirection, _force);
                    brain.ModifyLife(-_damageCharge);
                }
            }
            
            timer = 0f;
            _state = State.Recover;
        }
        if (_state == State.Recover && timer >= 1.25f)
        {
            timer = 0f;
            _state = State.Patrol;
        }
    }
        
}

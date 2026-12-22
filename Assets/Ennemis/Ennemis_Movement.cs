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
    [SerializeField] Rigidbody2D _rgb2D;
    [SerializeField] float _Speed;
    [SerializeField] float _force = 5f;
    [SerializeField] float _detectionRange = 0.75f;
    [SerializeField] float _hitboxRangeCharge = 5f;
    [SerializeField] GameObject _player;
    Rigidbody2D _rgb2DPlayer;
    [SerializeField] private int _damageCharge;
    
    float timer = 0f;
    bool _isKnockedBack = false;
    private Vector2 _chargeDirection;
    private State _state;
    Vector3 _target;
    LineRenderer lineRenderer;
    private Coroutine _chargeAggro;
    void Start()
    {
        if(_A != null &&  _B != null) _target = _A.position;
        lineRenderer = GetComponent<LineRenderer>();
        _rgb2DPlayer = _player.GetComponent<Rigidbody2D>();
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
        if (_isKnockedBack) return;
        Vector3 maPosition = transform.position;
        transform.position = Vector3.MoveTowards(transform.position, _target, _Speed * Time.deltaTime);
        if (Vector3.Distance(maPosition, _target) <= 0.5f)
        {
            _target = _target == _A.position ? _B.position : _A.position;
        }
        if (Vector3.Distance(maPosition, _player.transform.position) > 0.5f && Vector3.Distance(maPosition, _player.transform.position) < 1.0f)
        {
            transform.position = maPosition;
        }
    }
    private void Aggro()
    {
        if(_player == null || _chargeAggro !=null) return;
        float dist = Vector2.Distance(transform.position,_player.transform.position);
        if(dist <= _detectionRange)
        {
            _state = State.Windup;
            if (_state == State.Windup)
            {
                _chargeAggro = StartCoroutine(ChargeCoroutine());
            }
        }
    }
    IEnumerator ChargeCoroutine()
    {
        float timer = 0f;
        float signX = _player.transform.position.x < transform.position.x ? -1f : 1f;
        Vector3 startPos = transform.position;
        Vector3 endPos = startPos + new Vector3(signX * _hitboxRangeCharge,0f,0f);
        lineRenderer.enabled = true;
        lineRenderer.SetPosition(0, startPos);
        while(timer < 2)
        {
            if (!_isKnockedBack)
            {
                transform.position = startPos;
            }
            if (_isKnockedBack)
            {
                startPos = transform.position;
            }
            timer += Time.deltaTime;
            _spriteRenderer.color = Color.orange;
            lineRenderer.SetPosition(1, Vector3.Lerp(startPos, endPos, (timer / 1) *4) );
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
        timer += Time.deltaTime;
        if(_state == State.Patrol)
        {
            PatrolStep();
            Aggro();
        }
        if(_state == State.Charge)
        {
            float _signX = _player.transform.position.x < transform.position.x ? -1f : 1f;
            _chargeDirection = new Vector2(_signX, 0f);
            Collider2D[] _hits = Physics2D.OverlapCircleAll(transform.position, _hitboxRangeCharge);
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
        if (_state == State.Recover && timer >= 0.75f)
        {
            timer = 0f;
            _state = State.Patrol;
        }
    }
        
}

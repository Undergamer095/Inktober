using System.Collections;
using UnityEngine;

public class EntityMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rgb2D;
    [SerializeField] private float _speed = 5;
    [SerializeField] private float _jumpforce = 8f;
    [SerializeField] EntityBrain _entityBrain;
    [SerializeField] SpriteRenderer _spriteRenderer;
    [SerializeField] private LayerMask _groundLayer;
    [SerializeField] private float _groundCheckDistance = 0.1f;

    private Collider2D _collider;
    private float _speedModifier = 1f;
    Vector2 _direction;
    bool _isKnockedBack = false;
    bool _isGrounded = true;
    public bool IsGrounded => _isGrounded;
    public bool isKnockedBack => _isKnockedBack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Reset()
    {
        _rgb2D = GetComponent<Rigidbody2D>();
    }
    private void Start()
    {
        _collider = GetComponentInChildren<Collider2D>();
    }
    // Update is called once per frame
    public void UpdateDirection(Vector2 dir)
    {
        _direction = dir.normalized;
    }
    public void Jump()
    {
        if (_isGrounded)
        {
            _rgb2D.AddForce(Vector2.up * _jumpforce, ForceMode2D.Impulse);
        }      
    }
    public void SetSpeedMultiplier(float multiplier)
    {
        _speedModifier =multiplier;
    }

    public void ApplyKnockback(Vector3 direction,float force)
    {
        if (_isKnockedBack) return;
        if (_entityBrain.IsInvicible) return;
        _rgb2D.AddForce(direction * force, ForceMode2D.Impulse);
        StartCoroutine(KnockBackCoroutine());
    }

    IEnumerator KnockBackCoroutine()
    {
        float timer = 0f;
        _isKnockedBack=true;
        while(timer < 0.2f)
        {
            timer += Time.deltaTime;
            _spriteRenderer.color = Color.red;
            yield return null;
        }
        _isKnockedBack = false;
        _spriteRenderer.color = Color.white;
    }
    private void Update()
    {
        _isGrounded = Physics2D.Raycast(_collider.bounds.center, Vector2.down, _collider.bounds.extents.y +_groundCheckDistance, _groundLayer);
    }
    private void FixedUpdate()
    {
        if (!_isKnockedBack)
        {
            _rgb2D.linearVelocityX = _direction.x * (_speed * _speedModifier);
        }
    }
}

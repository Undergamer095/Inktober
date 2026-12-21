using System.Collections;
using UnityEngine;

public class Ennemis_Movement : MonoBehaviour
{
    [SerializeField] Transform _A;
    [SerializeField] Transform _B;
    [SerializeField] SpriteRenderer _spriteRenderer;
    [SerializeField] Rigidbody2D _rgb2D;
    [SerializeField] float _Speed;
    [SerializeField] GameObject _player;
    bool _isKnockedBack = false;
    Vector3 _target;
    void Start()
    {
        if(_A != null &&  _B != null) _target = _A.position;
    }

    public void ApplyKnockback(Vector2 direction, float force)
    {
        if (_isKnockedBack) return;
        _rgb2D.AddForce(direction * force, ForceMode2D.Impulse);
        StartCoroutine(KnockBackCoroutine());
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
    void Update()
    {
        Vector3 maPosition = transform.position;
        transform.position = Vector3.MoveTowards(transform.position, _target, _Speed*Time.deltaTime );
        if (Vector3.Distance(maPosition, _target) <= 0.5f)
        {
            _target = _target == _A.position ? _B.position : _A.position;
        }
        if(Vector3.Distance(maPosition, _player.transform.position) > 0.5f && Vector3.Distance(maPosition,_player.transform.position) < 1.0f)
        {
            transform.position = maPosition;
        }
    }
}

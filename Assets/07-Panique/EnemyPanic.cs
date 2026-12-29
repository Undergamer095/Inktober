using System.Collections;
using UnityEngine;

public class EnemyPanic : MonoBehaviour
{
    [SerializeField] float _speedPanic = 1.25f;
    [SerializeField] private Rigidbody2D _rgb2D;
    [SerializeField] SpriteRenderer _renderer;
    bool _isPanicking = false;
    public bool IsPanicking => _isPanicking;

    Coroutine _panic;

    public void StartPanic(Vector3 fromPosition)
    {
        if(_panic != null)
        {
            StopCoroutine(_panic);
        }
        _panic = StartCoroutine(CoroutinePanic(fromPosition));
    }

    IEnumerator CoroutinePanic(Vector2 fromPosition)
    {
        _isPanicking = true;
        float timer = 0f;
        float signX = _renderer.bounds.center.x +0.8< fromPosition.x ? -1f : 1f;

        while (timer < 1.5f)
        {
            timer += Time.deltaTime;
            _rgb2D.linearVelocity = new Vector3(_speedPanic * signX, 0f, 0f);
            yield return null;
        }
        _isPanicking =false;
        _rgb2D.linearVelocity = Vector3.zero;
        _panic = null;
    }

}

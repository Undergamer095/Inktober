using System;
using System.Collections;
using UnityEngine;

public class PlayerConfusion : MonoBehaviour
{
    [SerializeField] private float duration = 2f;
    [SerializeField] private SpriteRenderer _renderer;
    bool _isConfused = false;
    public bool IsConfused => _isConfused;
    Coroutine _coroutineConfusion;
    public void ApplyConfusion() {
        if (_coroutineConfusion != null)
        {
            StopCoroutine(_coroutineConfusion);
        }
        _coroutineConfusion = StartCoroutine(CoroutineConfusion());
    }
    IEnumerator CoroutineConfusion()
    {
        float timer = 0f;
        
        while (timer < duration)
        {
            timer += Time.deltaTime;
            _renderer.color = Color.purple;
            _isConfused = true;
            yield return null;
        }
        timer = 0f;
        _renderer.color = Color.white;
        _isConfused = false;
        _coroutineConfusion = null;
    }
}

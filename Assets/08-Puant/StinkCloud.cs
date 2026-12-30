using System.Collections;
using UnityEngine;

public class StinkCloud : MonoBehaviour
{
    [SerializeField] private ParticleSystem _stinkParticles;
    Coroutine _coroutineStinkCloud;
    void SetStinkActive(bool active)
    {
        if (_stinkParticles == null) return;
        if (active && !_stinkParticles.isPlaying) _stinkParticles.Play();
        if (!active && _stinkParticles.isPlaying) _stinkParticles.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
    public void StartStinkCloud()
    {
        if(_coroutineStinkCloud != null)
        {
            StopCoroutine(_coroutineStinkCloud);
        }
        _coroutineStinkCloud = StartCoroutine(CoroutineStinkCloud());

        Collider2D[] _hits = Physics2D.OverlapCircleAll(transform.position, 1f);
        foreach (Collider2D hit in _hits)
        {
            EntityBrain brain = hit.transform.root.GetComponentInChildren<EntityBrain>();
            EntityMovement movement = hit.transform.root.GetComponentInParent<EntityMovement>();
            if (brain != null && movement != null) {
                brain.ModifyLife(-10);
            }
        }
    }
    IEnumerator CoroutineStinkCloud()
    {
        float timer = 0f;
        while(timer < 2f)
        {
            timer += Time.deltaTime;
            SetStinkActive(true);
            yield return null;
        }
        SetStinkActive(false);
        timer = 0f;
        _coroutineStinkCloud = null;
    }
}

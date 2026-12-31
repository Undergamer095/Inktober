using UnityEngine;
using UnityEngine.Events;

public class RescueZone : MonoBehaviour
{
    public enum ZoneState { Idle, Active, Completed }
    [Header("Player")]
    [SerializeField] EntityBrain _entityBrain;
    [Header("Paramètres de la zone")]
    [SerializeField] private float _zoneRadius = 2.5f;
    [SerializeField] private float _rescueDuration = 6f;
    [SerializeField] private LayerMask _enemyLayers;

    [Header("Visuel")]
    [SerializeField] private SpriteRenderer _cageSprite;
    [SerializeField] private LineRenderer _zoneRing;
    [SerializeField] private ParticleSystem _rescueParticles;


    private float _progress = 0f;
    private ZoneState _state = ZoneState.Active;
    private bool _isContested = false;

    public bool IsContested => _isContested;

    void Start()
    {
        if (_zoneRing != null)
        {
            DrawZoneCircle(_zoneRing, (Vector2)transform.position, _zoneRadius);
        }
    }

    void Update()
    {
        if (_state != ZoneState.Active) return;

        Vector2 origin = (Vector2)transform.position;

        Collider2D[] hits = _enemyLayers.value != 0
            ? Physics2D.OverlapCircleAll(origin, _zoneRadius, _enemyLayers)
            : Physics2D.OverlapCircleAll(origin, _zoneRadius);

        _isContested = false;
        foreach (Collider2D hit in hits)
        {
            if (hit.transform.root == transform.root) continue;
            // Si tu n'utilises pas de LayerMask dédié, tu peux filtrer par composant :
            if (hit.GetComponentInParent<Ennemis_Movement>() != null || hit.GetComponentInParent<RamShockwave>() != null)
            {
                _isContested = true;
                break;
            }
        }

        // Met à jour le timer
        if (!_isContested)
        {
            _progress += Time.deltaTime;
        }

        UpdateVisuals();

        if (_progress >= _rescueDuration)
        {
            CompleteRescue();
        }
    }

    private void UpdateVisuals()
    {
        Color targetColor = _isContested ? Color.red : Color.Lerp(Color.yellow, Color.green, Mathf.Clamp01(_progress / _rescueDuration));

        if (_zoneRing != null)
        {
            _zoneRing.startColor = targetColor;
            _zoneRing.endColor = targetColor;
        }

        if (_cageSprite != null)
        {
            _cageSprite.color = _isContested ? new Color(1f, 0.4f, 0.4f) : Color.white;
        }
    }

    private void CompleteRescue()
    {
        _state = ZoneState.Completed;
        if (_zoneRing != null) _zoneRing.enabled = false;

        if (_rescueParticles != null)
        {
            _rescueParticles.transform.position = (Vector2)transform.position;
            _rescueParticles.Play();
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Ennemis_Movement ennemis_Movement = collision.transform.root.GetComponentInChildren<Ennemis_Movement>();
        if (ennemis_Movement != null)
        {
            Destroy(ennemis_Movement.gameObject);
            _entityBrain.ModifyLife(-10);
        }
    }
    private void DrawZoneCircle(LineRenderer lr, Vector2 center, float radius, int segments = 32)
    {
        lr.useWorldSpace = true;
        lr.loop = true;
        lr.positionCount = segments;
        lr.startWidth = 0.1f;
        lr.endWidth = 0.1f;

        for (int i = 0; i < segments; i++)
        {
            float angle = (i / (float)segments) * Mathf.PI * 2f;
            lr.SetPosition(i, center + new Vector2(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius));
        }
    }

}
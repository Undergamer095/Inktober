using UnityEngine;

public class EntityMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rgb2D;
    [SerializeField] private float _speed = 5;
    private float _speedModifier = 1f;
    Vector2 _direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Reset()
    {
        _rgb2D = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    public void UpdateDirection(Vector2 dir)
    {
        _direction = dir.normalized;
    }
    public void SetSpeedMultiplier(float multiplier)
    {
        _speedModifier =multiplier;
    }

    private void Update()
    {
        _rgb2D.linearVelocityX = _direction.x*(_speed * _speedModifier);
    }
}

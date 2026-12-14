using UnityEngine;

public class Cactus : MonoBehaviour
{
    [SerializeField] private float _force;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"Trigger touché par : {collision}");
        EntityMovement movement = collision.transform.root.GetComponentInChildren<EntityMovement>();
        EntityBrain brain = collision.transform.root.GetComponentInChildren<EntityBrain>();
        if(movement != null && brain !=null)
        {
            brain.ModifyLife(-10);
            Vector2 direction = (movement.transform.position -transform.position).normalized;
            movement.ApplyKnockback(direction, _force);
        }
    }
}

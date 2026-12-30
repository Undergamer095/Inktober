using UnityEngine;

public class RamShockwave : MonoBehaviour
{
    [SerializeField] private ParticleSystem _particleSystem;
    [SerializeField] private float _rangeShock = 1f;
    [SerializeField] private float _shockForce = 2f;

    public void ActivateShockWave()
    {
        if (_particleSystem != null) _particleSystem.Play();
        Collider2D[] _hits = Physics2D.OverlapCircleAll(transform.position, _rangeShock);
        foreach (Collider2D _hit in _hits)
        {
            if(_hit.transform.root == transform.root) continue;
            Vector3 dir = (_hit.transform.position - transform.position).normalized;
            Ennemis_Movement ennmisMovement = _hit.GetComponentInParent<Ennemis_Movement>();
            EnnemisBrain ennemisBrain = _hit.transform.root.GetComponentInChildren<EnnemisBrain>();
            if(ennmisMovement != null && ennemisBrain !=null)
            {
                ennmisMovement.ApplyKnockback(dir, _shockForce);
                ennemisBrain.ModifyLife(-10);
            }
            EntityMovement entityMovement = _hit.GetComponentInParent<EntityMovement>();
            EntityBrain entityBrain = _hit.transform.root.GetComponentInChildren<EntityBrain>();
            if(entityMovement != null && entityBrain !=null)
            {
                entityMovement.ApplyKnockback(dir, _shockForce);
                entityBrain.ModifyLife(-10);
            }
        }
    }
}

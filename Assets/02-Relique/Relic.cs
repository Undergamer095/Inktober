using System;
using UnityEngine;

public class Relic : MonoBehaviour
{
    [SerializeField] private float _speedRelic;
    [SerializeField] private float _durationRelic;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        EntityBrain player = collision.transform.root.GetComponentInChildren<EntityBrain>();
        if(player != null)
        {
            player.ActivateStartBoost(_durationRelic,_speedRelic);
            Destroy(gameObject);
        }
    }
}

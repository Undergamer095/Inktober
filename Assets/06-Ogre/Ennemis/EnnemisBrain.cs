using UnityEngine;

public class EnnemisBrain : MonoBehaviour
{
    [SerializeField] int _life = 10;
    [SerializeField] int _maxlife = 10;
    // Update is called once per frame
    public void ModifyLife(int amount)
    {
        _life += amount;
        _life = Mathf.Clamp(_life, 0, _maxlife);
    }
    void Update()
    {
        //Debug.Log("Vie ennemis " + _life);
        if(_life <= 0)
        {
            Destroy(transform.parent.gameObject);
        }
    }
}

using UnityEngine;

public class Apparition_Ennemis : MonoBehaviour
{

    [SerializeField] private Transform _Apparition1;
    [SerializeField] private Transform _Apparition2;
    [SerializeField] private float _nbApparition1;
    [SerializeField] private float _nbApparition2;
    [SerializeField] private GameObject[] _ennemis;
    [SerializeField] float _ecart = 1f;
    private Vector3 PointEcart(Transform point)
    {
        Vector2 decalage = Random.insideUnitCircle * _ecart;
        return point.position + (Vector3)decalage;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            SpawnEnnemis();
        }
    }

    private void SpawnEnnemis()
    {
        int index = Random.Range(0, _ennemis.Length);
        while(_nbApparition1 > 0)
        {
            Instantiate(_ennemis[index],PointEcart(_Apparition1),Quaternion.identity);
            index = Random.Range(0, _ennemis.Length);
            _nbApparition1--;
        }
        while (_nbApparition2 > 0) {
            Instantiate(_ennemis[index],PointEcart(_Apparition2),Quaternion.identity);
            index = Random.Range(0,_ennemis.Length);
            _nbApparition1--;
        }
    }
}

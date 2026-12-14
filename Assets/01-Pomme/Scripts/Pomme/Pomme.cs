using UnityEngine;
using System.Collections.Generic;
enum AppleState
{
    Fresh,
    Ripe,
    Rotten
}
public class Pomme : MonoBehaviour
{
    [SerializeField] float _delay_Between_Fresh_And_Ripe = 6f;
    [SerializeField] float _delay_Between_Ripe_And_Rotten = 4f;
    [SerializeField] Sprite[] _spriteRenderer = new Sprite[3];
    private SpriteRenderer _actualSprite;
    AppleState _state = AppleState.Fresh;
    float elapsedTime = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _actualSprite = GetComponent<SpriteRenderer>();
       _actualSprite.sprite = _spriteRenderer[0];
    }

    // Update is called once per frame
    void Update()
    {
        elapsedTime += Time.deltaTime;
        UpdateAppleState();

    }

    int LifeAppleState()
    {
        if (_state == AppleState.Fresh) return 10;
        if(_state == AppleState.Ripe) return 30;
        if (_state == AppleState.Rotten) return -20;
        return 0;
        
    }
    private void UpdateAppleState()
    {
        if (elapsedTime > _delay_Between_Fresh_And_Ripe && _state == AppleState.Fresh)
        {
            _state = AppleState.Ripe;
            _actualSprite.sprite = _spriteRenderer[1];
            elapsedTime = 0;
        }
        else if (elapsedTime > _delay_Between_Ripe_And_Rotten && _state == AppleState.Ripe)
        {
            _state = AppleState.Rotten;
            _actualSprite.sprite = _spriteRenderer[2];
            elapsedTime = 0;
        }
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"Trigger touché par : {collision.name}");
        EntityBrain Player = collision.transform.root.GetComponentInChildren<EntityBrain>();
        Debug.Log($"EntityBrain trouvé : {Player}");
        if (Player!= null)
        {
            Player.ModifyLife(LifeAppleState()); 
            Destroy(gameObject);
        }
    }
}

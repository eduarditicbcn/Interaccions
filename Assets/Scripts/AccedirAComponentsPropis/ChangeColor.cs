using UnityEngine;

public class ChangeColor : MonoBehaviour
{
    public Color NewColor;
    private SpriteRenderer _sprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // La manera antiga sería aquesta: _sprite = GetComponent<SpriteRenderer>();
        
        if(TryGetComponent<SpriteRenderer>(out _sprite))
        {
            _sprite.color = NewColor;
        }
        else
        {
            Debug.Log("Falta el component Sprite renderer"); // no troba el component
        }
    }

    
}

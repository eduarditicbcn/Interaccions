using UnityEngine;

public class ChangeColorOnImpact : MonoBehaviour
{
    [SerializeField] Transform _target; //Encara que sigui privada si posem SerializeField, podrem editar la variable desde l'inspector de unity.

    SpriteRenderer _spriteAquestGB;

    bool _move = true;
    private void Start()
    {
        _spriteAquestGB = GetComponent<SpriteRenderer>();
    }
    // Update is called once per frame
    void Update()
    {
        if (_move)
        {
            Vector3 dir = _target.position - transform.position;
            dir.Normalize();
            transform.position += dir * Time.deltaTime ;
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Quan ocrri el event de colisió, podem accedir al spriteRenderer del element amb que colisiumen i que tinguin el mateix color.
        if(collision.gameObject.TryGetComponent<SpriteRenderer>(out var spriteColision))
        {
            _spriteAquestGB.color = spriteColision.color;
            _move = false;
        }
    }
}

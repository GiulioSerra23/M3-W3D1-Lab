

using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float _speed = 2;

    private PlayerController _player;
    private Rigidbody2D _rb;

    private void Awake()
    {
        _player = FindObjectOfType<PlayerController>();   
        _rb = GetComponent<Rigidbody2D>();
    }
    
    private void EnemyMovement()
    {
        if (_player != null)
        {
            Vector2 currentPos = transform.position;
            Vector2 targetPos = _player.transform.position;

            Vector2 NewPos = Vector2.MoveTowards(currentPos, targetPos, _speed * Time.deltaTime);

            transform.position = NewPos;
        }       
    }

    private void StopEnemy()
    {
        _rb.velocity = Vector2.zero;
        _rb.MovePosition(_rb.position);
    }

    private void FixedUpdate()
    {
        EnemyMovement();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(Tags.Player))
        {
            Destroy(collision.gameObject);
            StopEnemy();            
        }
    }

    private void OnDisable()
    {
        Debug.Log($"{gameObject.name} è morto");
    }
}

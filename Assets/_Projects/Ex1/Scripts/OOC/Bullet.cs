

using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float _speed = 2f;

    private Rigidbody2D _rb;

    public void SetUp(Vector2 direction)
    {
        if (_rb == null)
        {
            _rb = GetComponent<Rigidbody2D>();
        }
         _rb.velocity = direction * _speed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag(Tags.Enemy))
        {
            Destroy(collision.gameObject);
        }

        Destroy(gameObject);
    }

    private void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}

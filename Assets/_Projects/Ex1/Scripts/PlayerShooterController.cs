

using UnityEngine;

public class PlayerShooterController : MonoBehaviour
{
    [SerializeField] private Bullet _bullet;
    [SerializeField] private float _fireRate = 0.5f;
    [SerializeField] private float _fireRange = 3;

    private float _lastShot;

    public GameObject FindNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag(Tags.Enemy);
        if (enemies.Length == 0) return null;

        GameObject nearestEnemy = enemies[0];
        float nearestDistance = Vector2.Distance(transform.position, nearestEnemy.transform.position);

        for (int i = 1; i < enemies.Length; i++)
        {
            float distance = Vector2.Distance(transform.position, enemies[i].transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemies[i];
            }
        }

        return nearestEnemy;
    }

    private bool CanShotNow()
    {
        return Time.time - _lastShot > _fireRate;
    }

    private void Shoot()
    {
        GameObject nearestEnemy = FindNearestEnemy();
        if (nearestEnemy == null) return;
        
        float distance = Vector2.Distance(transform.position, nearestEnemy.transform.position);
        if (distance > _fireRange) return;

        Vector2 direction = (nearestEnemy.transform.position - transform.position).normalized;

        Bullet clonedBullet = Instantiate(_bullet);
        clonedBullet.transform.position = transform.position;
        clonedBullet.SetUp(direction);        
    }

    public void TryToShoot()
    {
        if (CanShotNow())
        {
            Shoot();
            _lastShot = Time.time;
        }
    }

    private void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            TryToShoot();
        }
    }
}

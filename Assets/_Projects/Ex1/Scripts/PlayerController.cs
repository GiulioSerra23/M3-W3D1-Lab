

using UnityEngine;

public class PlayerController : MonoBehaviour
{    
    private TopDownMover2D _mover;
    private PlayerShooterController _shooter;
    
    private void Awake()
    {
        _mover = GetComponent<TopDownMover2D>();
        _shooter = GetComponent<PlayerShooterController>();
    }

    private void Update()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector2 input = new Vector2(h, v);

        _mover.SetAndNormalizeInput(input);
    }

    private void OnDisable()
    {
        Debug.Log($"{gameObject.name} è morto");
    }
}

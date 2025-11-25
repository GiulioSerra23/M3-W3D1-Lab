

using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _target;

    private float offSet;

    private void LateUpdate()
    {
        if (_target != null)
        {
            offSet = transform.position.z;

            Vector3 newPos = _target.position;
            newPos.z = offSet;
            transform.position = newPos;
        }
    }
}

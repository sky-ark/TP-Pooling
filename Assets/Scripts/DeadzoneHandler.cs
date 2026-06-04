using UnityEngine;

public class DeadZoneHandler : MonoBehaviour
{
    [SerializeField] private bool _usePool = true;

    private void OnCollisionEnter(Collision other)
    {
        if (_usePool) {
            Pool.Destroy(other.gameObject);
        }
        else {
            Destroy(other.gameObject);
        }

    }
}
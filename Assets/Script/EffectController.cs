using UnityEngine;

public class EffectController : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float lifeTime = 0.2f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }
}

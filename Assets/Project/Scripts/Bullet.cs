using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float lifeTime;

    private float lifeTimer;

    private void Update()
    {
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= lifeTime)
        {
            Destroy(gameObject);
        }
    }
}

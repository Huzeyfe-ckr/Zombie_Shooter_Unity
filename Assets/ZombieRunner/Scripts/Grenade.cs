using UnityEngine;

// Une grenade : elle rebondit (Rigidbody) puis explose au bout de quelques secondes.
public class Grenade : MonoBehaviour
{
    public float delai = 2.5f;
    public GameObject prefabExplosion;

    void Start()
    {
        Invoke(nameof(Exploser), delai);
    }

    void Exploser()
    {
        Instantiate(prefabExplosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}

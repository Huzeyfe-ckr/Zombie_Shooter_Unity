using UnityEngine;

// Un baril rouge : une balle ou une explosion le fait sauter.
public class BarilExplosif : MonoBehaviour
{
    public GameObject prefabExplosion;
    bool explose = false;

    public void Exploser()
    {
        if (explose) return; // il ne peut exploser qu'une fois
        explose = true;
        Invoke(nameof(Boum), 0.15f); // petit délai : les barils voisins sautent l'un après l'autre
    }

    void Boum()
    {
        Instantiate(prefabExplosion, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        Destroy(gameObject);
    }
}

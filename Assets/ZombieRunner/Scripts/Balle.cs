using UnityEngine;

// Une balle : elle avance tout droit puis disparaît au bout de quelques secondes.
public class Balle : MonoBehaviour
{
    public float vitesse = 20f;
    public float duree = 2f;

    void Start()
    {
        Destroy(gameObject, duree); // supprimée automatiquement après "duree" secondes
    }

    void Update()
    {
        transform.Translate(Vector3.forward * vitesse * Time.deltaTime);
    }
}

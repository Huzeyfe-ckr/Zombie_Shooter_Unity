using UnityEngine;

// Une balle : elle avance tout droit et disparaît dès qu'elle touche quelque chose.
public class Balle : MonoBehaviour
{
    public float vitesse = 30f;
    public float duree = 2f;   // détruite au bout de 2 secondes si elle ne touche rien
    public int degats = 1;

    void Start()
    {
        Destroy(gameObject, duree);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * vitesse * Time.deltaTime);
    }

    // Appelée par Unity quand la balle entre dans un autre collider.
    void OnTriggerEnter(Collider autre)
    {
        // On ignore le joueur (c'est lui qui tire), les autres balles et les loots.
        if (autre.CompareTag("Player") || autre.GetComponent<Balle>() != null || autre.GetComponent<Loot>() != null) return;

        // Si c'est un zombie, il perd de la vie.
        Zombie zombie = autre.GetComponent<Zombie>();
        if (zombie != null) zombie.PrendreDesDegats(degats);

        // Si c'est un baril rouge, il explose.
        BarilExplosif baril = autre.GetComponentInParent<BarilExplosif>();
        if (baril != null) baril.Exploser();

        // Zombie, baril, sol ou mur : la balle disparaît.
        Destroy(gameObject);
    }
}

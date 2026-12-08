using UnityEngine;

// Une explosion (grenade, baril, zombie explosif).
// Au moment où elle apparaît, elle blesse tout ce qui est autour d'elle, puis disparaît.
public class Explosion : MonoBehaviour
{
    public float rayon = 5f;          // distance jusqu'où elle fait des dégâts
    public int degatsZombies = 6;
    public int degatsJoueur = 1;
    public float force = 6f;          // pousse le joueur
    public AudioClip son;

    void Start()
    {
        AudioSource.PlayClipAtPoint(son, transform.position, 1f);

        // Physics.OverlapSphere donne tous les colliders dans une sphère autour de l'explosion.
        foreach (Collider objet in Physics.OverlapSphere(transform.position, rayon))
        {
            Zombie zombie = objet.GetComponent<Zombie>();
            if (zombie != null) zombie.PrendreDesDegats(degatsZombies);

            BarilExplosif baril = objet.GetComponentInParent<BarilExplosif>();
            if (baril != null) baril.Exploser(); // explosion en chaîne !

            if (objet.CompareTag("Player"))
            {
                GameManager.instance.JoueurTouche(degatsJoueur);
                objet.GetComponent<Rigidbody>().AddExplosionForce(force, transform.position, rayon, 1f, ForceMode.Impulse);
            }
        }

        // La caméra tremble, plus fort si on est près.
        Joueur joueur = FindAnyObjectByType<Joueur>();
        float distance = Vector3.Distance(joueur.transform.position, transform.position);
        joueur.Secouer(Mathf.Clamp01(1f - distance / 25f) * 0.4f);

        Invoke(nameof(EteindreLumiere), 0.15f);          // le flash de lumière ne dure qu'un instant
        Destroy(gameObject, 3f);                          // on laisse le temps à la fumée de disparaître
    }

    void EteindreLumiere()
    {
        GetComponentInChildren<Light>().enabled = false;
    }
}

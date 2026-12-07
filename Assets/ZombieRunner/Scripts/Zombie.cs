using UnityEngine;

// Un zombie : il marche vers le joueur.
// Touché par une balle -> il meurt. S'il touche le joueur -> le joueur perd une vie.
public class Zombie : MonoBehaviour
{
    public float vitesse = 2f;
    Transform joueur;

    void Start()
    {
        joueur = GameObject.FindWithTag("Player").transform;
    }

    void Update()
    {
        if (GameManager.instance.partieFinie) return;

        Vector3 cible = new Vector3(joueur.position.x, 0f, joueur.position.z); // on reste au sol
        transform.position = Vector3.MoveTowards(transform.position, cible, vitesse * Time.deltaTime);
        transform.LookAt(cible); // il regarde le joueur
    }

    // Appelée par Unity quand quelque chose entre dans le collider "Is Trigger" du zombie.
    void OnTriggerEnter(Collider autre)
    {
        if (autre.GetComponent<Balle>() != null)
        {
            Destroy(autre.gameObject); // la balle disparaît
            Destroy(gameObject);       // le zombie aussi
            GameManager.instance.ZombieTue();
        }
        else if (autre.CompareTag("Player"))
        {
            GameManager.instance.JoueurTouche();
            Destroy(gameObject);
        }
    }
}

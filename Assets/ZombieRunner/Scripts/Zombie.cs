using UnityEngine;
using UnityEngine.AI;

// Un zombie : il marche vers le joueur en contournant les obstacles (grâce au NavMesh).
// Il faut le toucher plusieurs fois pour le tuer. S'il touche le joueur, le joueur perd une vie.
public class Zombie : MonoBehaviour
{
    public float vitesse = 2.5f;
    public int vie = 3;              // nombre de balles pour le tuer
    public int degatsAuJoueur = 1;   // vies retirées au joueur s'il le touche
    public AudioClip sonTouche;      // quand une balle le touche
    public AudioClip sonMort;        // quand il meurt
    public GameObject effetMort;     // l'explosion de morceaux quand il meurt
    public Transform barreDeVie;     // la barre au-dessus de sa tête
    public Transform remplissage;    // la partie rouge de la barre, qu'on rétrécit

    Transform joueur;
    NavMeshAgent agent;  // le composant qui calcule le chemin et fait marcher le zombie
    Renderer rendu;
    Color couleurNormale;
    int vieMax;

    void Start()
    {
        joueur = GameObject.FindWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = vitesse;
        rendu = GetComponentInChildren<Renderer>();
        couleurNormale = rendu.material.color;
        vieMax = vie;
        barreDeVie.gameObject.SetActive(false); // cachée tant qu'il n'est pas blessé
    }

    void Update()
    {
        if (GameManager.instance.partieFinie) return;

        // On donne la position du joueur comme destination : l'agent trouve le chemin tout seul
        // (il contourne les cabanes et les arbres, et suit les collines).
        agent.SetDestination(joueur.position);

        // La barre de vie est toujours tournée vers la caméra.
        barreDeVie.rotation = Camera.main.transform.rotation;
    }

    // Appelée par la balle quand elle touche le zombie.
    public void PrendreDesDegats(int degats)
    {
        if (vie <= 0) return; // déjà mort

        vie -= degats;
        AudioSource.PlayClipAtPoint(sonTouche, transform.position);

        // On affiche la barre et on la rétrécit (ex : 2 vies sur 3 -> 2/3 de la longueur).
        barreDeVie.gameObject.SetActive(true);
        remplissage.localScale = new Vector3((float)vie / vieMax, 1f, 1f);

        // Il devient rouge un court instant et recule un peu.
        rendu.material.color = Color.red;
        Invoke(nameof(RemettreCouleur), 0.1f);
        agent.Move(-transform.forward * 0.5f);

        if (vie <= 0)
        {
            AudioSource.PlayClipAtPoint(sonMort, transform.position);
            Instantiate(effetMort, transform.position + Vector3.up, Quaternion.identity);
            GameManager.instance.ZombieTue();
            Destroy(gameObject);
        }
    }

    void RemettreCouleur()
    {
        rendu.material.color = couleurNormale;
    }

    // S'il touche le joueur : le joueur perd une vie et le zombie disparaît.
    void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            GameManager.instance.JoueurTouche(degatsAuJoueur);
            Destroy(gameObject);
        }
    }
}

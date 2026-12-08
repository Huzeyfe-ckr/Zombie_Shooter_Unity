using UnityEngine;
using UnityEngine.AI;

// Un zombie : il marche vers le joueur en contournant les obstacles (grâce au NavMesh).
// Il faut le toucher plusieurs fois pour le tuer. S'il touche le joueur, le joueur perd des vies.
// Le même script sert pour tous les types (normal, coureur, gros, explosif) : seuls les réglages changent.
public class Zombie : MonoBehaviour
{
    [Header("Réglages")]
    public float vitesse = 3f;
    public int vie = 3;                   // nombre de balles pour le tuer
    public int degatsAuJoueur = 1;        // vies retirées au joueur s'il le touche
    public GameObject explosionALaMort;   // seulement pour le zombie explosif (sinon vide)

    [Header("Loot (objets lâchés à sa mort)")]
    public GameObject[] loots;
    [Range(0f, 1f)]
    public float chanceLoot = 0.3f;       // 0.3 = 3 chances sur 10

    [Header("Sons et effets")]
    public AudioClip sonTouche;           // quand une balle le touche
    public AudioClip sonMort;             // quand il meurt
    public AudioClip[] grognements;       // il grogne de temps en temps
    public GameObject effetMort;          // les morceaux qui volent quand il meurt
    public Transform barreDeVie;          // la barre au-dessus de sa tête
    public Transform remplissage;         // la partie rouge de la barre, qu'on rétrécit

    Transform joueur;
    NavMeshAgent agent;  // le composant qui calcule le chemin et fait marcher le zombie
    AudioSource source;  // le haut-parleur du zombie (pour les grognements)
    Renderer rendu;
    Color couleurNormale;
    int vieMax;

    void Start()
    {
        joueur = GameObject.FindWithTag("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        agent.speed = vitesse;
        rendu = GetComponentInChildren<SkinnedMeshRenderer>();
        couleurNormale = rendu.material.color;
        vieMax = vie;
        barreDeVie.gameObject.SetActive(false); // cachée tant qu'il n'est pas blessé

        // L'animation de course va plus vite si le zombie est rapide.
        GetComponentInChildren<Animator>().speed = vitesse / 3f;

        // Grognements : une voix un peu différente pour chaque zombie, à intervalles au hasard.
        source = GetComponent<AudioSource>();
        source.pitch = Random.Range(0.85f, 1.15f) / transform.localScale.y; // les gros ont une voix plus grave
        InvokeRepeating(nameof(Grogner), Random.Range(0.5f, 4f), Random.Range(4f, 8f));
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

    void Grogner()
    {
        source.PlayOneShot(grognements[Random.Range(0, grognements.Length)]);
    }

    // Appelée par les balles et les explosions.
    public void PrendreDesDegats(int degats)
    {
        if (vie <= 0) return; // déjà mort

        vie -= degats;
        AudioSource.PlayClipAtPoint(sonTouche, transform.position);

        // On affiche la barre et on la rétrécit (ex : 2 vies sur 3 -> 2/3 de la longueur).
        barreDeVie.gameObject.SetActive(true);
        remplissage.localScale = new Vector3(Mathf.Max(0f, (float)vie / vieMax), 1f, 1f);

        // Il devient rouge un court instant et recule un peu.
        rendu.material.color = Color.red;
        Invoke(nameof(RemettreCouleur), 0.1f);
        agent.Move(-transform.forward * 0.5f);

        if (vie <= 0) Mourir();
    }

    void Mourir()
    {
        AudioSource.PlayClipAtPoint(sonMort, transform.position);
        Instantiate(effetMort, transform.position + Vector3.up, Quaternion.identity);

        // Le zombie explosif explose en mourant (attention aux autres zombies... et à toi !).
        if (explosionALaMort != null)
            Instantiate(explosionALaMort, transform.position + Vector3.up, Quaternion.identity);

        // Parfois, il lâche un objet.
        if (loots.Length > 0 && Random.value < chanceLoot)
            Instantiate(loots[Random.Range(0, loots.Length)], transform.position + Vector3.up * 0.8f, Quaternion.identity);

        GameManager.instance.ZombieTue();
        Destroy(gameObject);
    }

    void RemettreCouleur()
    {
        rendu.material.color = couleurNormale;
    }

    // S'il touche le joueur : il le blesse (ou il explose) et il disparaît.
    void OnTriggerEnter(Collider autre)
    {
        if (!autre.CompareTag("Player") || vie <= 0) return;

        if (explosionALaMort != null)
            Instantiate(explosionALaMort, transform.position + Vector3.up, Quaternion.identity);
        else
            GameManager.instance.JoueurTouche(degatsAuJoueur);

        vie = 0;
        Destroy(gameObject);
    }
}

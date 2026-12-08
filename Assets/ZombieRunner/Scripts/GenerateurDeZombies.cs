using UnityEngine;

// Le générateur : crée des zombies sur les points d'apparition (les cercles violets),
// de plus en plus vite. Il fait aussi apparaître des trousses de soin de temps en temps.
public class GenerateurDeZombies : MonoBehaviour
{
    [Header("Zombies")]
    public GameObject prefabZombie;
    public GameObject prefabGrosZombie;     // plus lent mais beaucoup plus résistant
    [Range(0f, 1f)]
    public float chanceGrosZombie = 0.2f;   // 0.2 = 1 zombie sur 5 est un gros
    public Transform[] pointsApparition;
    public float delai = 3f;           // secondes entre deux zombies au début
    public float delaiMinimum = 1.5f;  // le plus rapide possible
    public float acceleration = 0.08f; // on retire ce temps après chaque zombie

    [Header("Trousses de soin")]
    public GameObject prefabSoin;
    public float delaiSoin = 15f;      // une trousse toutes les 15 secondes
    public float rayonSoin = 25f;      // à moins de 25 m du centre de la carte

    void Start()
    {
        Invoke(nameof(CreerZombie), 2f); // premier zombie après 2 secondes
        InvokeRepeating(nameof(CreerSoin), delaiSoin, delaiSoin);
    }

    void CreerZombie()
    {
        if (GameManager.instance.partieFinie) return;

        // Zombie normal ou gros zombie ? On tire au sort.
        GameObject modele = prefabZombie;
        if (Random.value < chanceGrosZombie) modele = prefabGrosZombie;

        // On choisit un point d'apparition au hasard et on y crée le zombie (objet créé pendant la partie).
        Transform point = pointsApparition[Random.Range(0, pointsApparition.Length)];
        Instantiate(modele, point.position, Quaternion.identity);

        // Le prochain arrivera un peu plus vite.
        delai = Mathf.Max(delaiMinimum, delai - acceleration);
        Invoke(nameof(CreerZombie), delai);
    }

    void CreerSoin()
    {
        if (GameManager.instance.partieFinie) return;

        // Une position au hasard dans un cercle, posée 1 m au-dessus du sol.
        Vector2 hasard = Random.insideUnitCircle * rayonSoin;
        Vector3 position = new Vector3(hasard.x, 0f, hasard.y);
        position.y = Terrain.activeTerrain.SampleHeight(position) + 1f;
        Instantiate(prefabSoin, position, Quaternion.identity);
    }
}

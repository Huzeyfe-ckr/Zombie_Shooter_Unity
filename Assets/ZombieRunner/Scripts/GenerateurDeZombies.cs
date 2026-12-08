using UnityEngine;

// Le générateur : crée des zombies sur les points d'apparition (les cercles violets),
// de plus en plus vite.
public class GenerateurDeZombies : MonoBehaviour
{
    public GameObject prefabZombie;
    public Transform[] pointsApparition;
    public float delai = 3f;           // secondes entre deux zombies au début
    public float delaiMinimum = 1.2f;  // le plus rapide possible
    public float acceleration = 0.08f; // on retire ce temps après chaque zombie

    void Start()
    {
        Invoke(nameof(CreerZombie), 2f); // premier zombie après 2 secondes
    }

    void CreerZombie()
    {
        if (GameManager.instance.partieFinie) return;

        // On choisit un point d'apparition au hasard et on y crée un zombie (objet créé pendant la partie).
        Transform point = pointsApparition[Random.Range(0, pointsApparition.Length)];
        Instantiate(prefabZombie, point.position, Quaternion.identity);

        // Le prochain arrivera un peu plus vite.
        delai = Mathf.Max(delaiMinimum, delai - acceleration);
        Invoke(nameof(CreerZombie), delai);
    }
}

using UnityEngine;

// Le générateur : il crée un zombie toutes les "delai" secondes, à une position au hasard.
public class GenerateurDeZombies : MonoBehaviour
{
    public GameObject prefabZombie;
    public float delai = 1.5f;   // secondes entre deux zombies
    public float largeur = 6f;   // les zombies apparaissent entre -largeur et +largeur sur l'axe X

    void Start()
    {
        // Appelle CreerZombie après 1 seconde, puis toutes les "delai" secondes.
        InvokeRepeating(nameof(CreerZombie), 1f, delai);
    }

    void CreerZombie()
    {
        if (GameManager.instance.partieFinie) return;

        Vector3 position = transform.position + new Vector3(Random.Range(-largeur, largeur), 0f, 0f);
        Instantiate(prefabZombie, position, Quaternion.identity); // objet créé pendant la partie
    }
}

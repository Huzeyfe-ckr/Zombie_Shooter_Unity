using UnityEngine;

// Un zombie : il marche vers le joueur en suivant les collines.
// Il faut le toucher plusieurs fois pour le tuer. S'il touche le joueur, le joueur perd une vie.
public class Zombie : MonoBehaviour
{
    public float vitesse = 2.5f;
    public int vie = 3;          // nombre de balles pour le tuer

    Transform joueur;
    Terrain terrain;
    Renderer rendu;
    Color couleurNormale;

    void Start()
    {
        joueur = GameObject.FindWithTag("Player").transform;
        terrain = Terrain.activeTerrain;
        rendu = GetComponentInChildren<Renderer>();
        couleurNormale = rendu.material.color;
    }

    void Update()
    {
        if (GameManager.instance.partieFinie) return;

        // Avancer vers le joueur...
        Vector3 cible = new Vector3(joueur.position.x, transform.position.y, joueur.position.z);
        Vector3 position = Vector3.MoveTowards(transform.position, cible, vitesse * Time.deltaTime);

        // ...en restant collé au sol (il monte et descend avec le terrain).
        position.y = terrain.SampleHeight(position) + terrain.transform.position.y;
        transform.position = position;

        transform.LookAt(new Vector3(joueur.position.x, transform.position.y, joueur.position.z));
    }

    // Appelée par la balle quand elle touche le zombie.
    public void PrendreDesDegats(int degats)
    {
        if (vie <= 0) return; // déjà mort

        vie -= degats;

        // Il devient rouge un court instant et recule un peu.
        rendu.material.color = Color.red;
        Invoke(nameof(RemettreCouleur), 0.1f);
        transform.position -= transform.forward * 0.5f;

        if (vie <= 0)
        {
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
            GameManager.instance.JoueurTouche();
            Destroy(gameObject);
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

// Le personnage : il se déplace avec Z Q S D, saute avec Espace et tire tout seul vers l'avant.
public class Joueur : MonoBehaviour
{
    public float vitesse = 6f;          // vitesse de déplacement (mètres par seconde)
    public float forceSaut = 7f;        // force de l'impulsion du saut
    public GameObject prefabBalle;      // la balle à créer à chaque tir
    public Transform pointDeTir;        // d'où partent les balles
    public float delaiEntreTirs = 0.3f; // secondes entre deux tirs

    Rigidbody rb;
    Animator animator;
    bool auSol = true;
    float prochainTir = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        if (GameManager.instance.partieFinie) return;
        Keyboard clavier = Keyboard.current;
        if (clavier == null) return;

        // 1. Déplacement. Unity lit la POSITION des touches d'un clavier anglais :
        //    wKey = touche Z, aKey = touche Q sur un clavier AZERTY.
        float x = 0f;
        float z = 0f;
        if (clavier.aKey.isPressed) x = -1f; // Q : gauche
        if (clavier.dKey.isPressed) x = 1f;  // D : droite
        if (clavier.wKey.isPressed) z = 1f;  // Z : avancer
        if (clavier.sKey.isPressed) z = -1f; // S : reculer

        Vector3 direction = new Vector3(x, 0f, z).normalized;
        // On garde la vitesse verticale (y) pour ne pas casser le saut ni la chute.
        rb.linearVelocity = new Vector3(direction.x * vitesse, rb.linearVelocity.y, direction.z * vitesse);

        // 2. Saut : seulement si on touche le sol.
        if (clavier.spaceKey.wasPressedThisFrame && auSol)
        {
            rb.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);
            auSol = false;
        }

        // 3. Tir automatique : on CRÉE une balle pendant la partie.
        if (Time.time >= prochainTir)
        {
            Instantiate(prefabBalle, pointDeTir.position, pointDeTir.rotation);
            prochainTir = Time.time + delaiEntreTirs;
        }

        // 4. Animation : course si on bouge, attente sinon.
        if (animator != null) animator.SetBool("Court", direction != Vector3.zero);
    }

    // Appelée par Unity quand le personnage touche un objet solide.
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == "Sol") auSol = true; // il est retombé : il peut ressauter
    }
}

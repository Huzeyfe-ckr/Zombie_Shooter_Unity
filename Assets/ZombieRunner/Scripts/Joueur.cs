using UnityEngine;
using UnityEngine.InputSystem;

// Le personnage, vu à la première personne (la caméra est à la place de ses yeux).
// Souris : regarder   Z Q S D : bouger   Shift : courir   Espace : sauter   Clic gauche (ou F) : tirer
public class Joueur : MonoBehaviour
{
    [Header("Déplacement")]
    public float vitesse = 5f;
    public float vitesseCourse = 9f;   // quand on maintient Shift
    public float forceSaut = 6f;

    [Header("Regard")]
    public Transform tete;             // la caméra (enfant du joueur, au niveau des yeux)
    public Transform modele;           // le personnage 3D (on le tourne dans la même direction que le regard)
    public float sensibiliteSouris = 0.1f;

    [Header("Tir")]
    public GameObject prefabBalle;     // le modèle de balle à créer
    public Transform pointDeTir;       // le bout de l'arme
    public float delaiEntreTirs = 0.2f;
    public AudioClip sonTir;

    Rigidbody rb;
    Animator animator;
    float rotationHorizontale = 0f;    // gauche / droite (en degrés)
    float rotationVerticale = 0f;      // haut / bas (en degrés)
    float prochainTir = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>();

        // On cache la souris et on la bloque au centre de l'écran.
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (GameManager.instance.partieFinie) return;

        Keyboard clavier = Keyboard.current;
        Mouse souris = Mouse.current;
        if (clavier == null || souris == null) return;

        // 1. REGARDER avec la souris
        Vector2 mouvementSouris = souris.delta.ReadValue() * sensibiliteSouris;
        rotationHorizontale += mouvementSouris.x;
        rotationVerticale -= mouvementSouris.y;
        rotationVerticale = Mathf.Clamp(rotationVerticale, -80f, 80f); // on ne peut pas se retourner la tête
        tete.localRotation = Quaternion.Euler(rotationVerticale, rotationHorizontale, 0f);
        modele.localRotation = Quaternion.Euler(0f, rotationHorizontale, 0f);

        // 2. SE DÉPLACER (par rapport à la direction du regard)
        float x = 0f, z = 0f;
        if (clavier.aKey.isPressed) x = -1f;   // Q sur un clavier AZERTY
        if (clavier.dKey.isPressed) x = 1f;
        if (clavier.wKey.isPressed) z = 1f;    // Z sur un clavier AZERTY
        if (clavier.sKey.isPressed) z = -1f;

        Vector3 direction = Quaternion.Euler(0f, rotationHorizontale, 0f) * new Vector3(x, 0f, z).normalized;
        float v = clavier.leftShiftKey.isPressed ? vitesseCourse : vitesse;
        rb.linearVelocity = new Vector3(direction.x * v, rb.linearVelocity.y, direction.z * v);

        // 3. SAUTER (seulement si on a les pieds sur le sol)
        if (clavier.spaceKey.wasPressedThisFrame && EstAuSol())
            rb.AddForce(Vector3.up * forceSaut, ForceMode.Impulse);

        // 4. TIRER : on crée une balle au bout de l'arme
        bool veutTirer = souris.leftButton.isPressed || clavier.fKey.isPressed;
        if (veutTirer && Time.time >= prochainTir)
        {
            Instantiate(prefabBalle, pointDeTir.position, pointDeTir.rotation);
            AudioSource.PlayClipAtPoint(sonTir, pointDeTir.position, 0.5f);
            prochainTir = Time.time + delaiEntreTirs;
        }

        // Animation : course ou attente
        if (animator != null) animator.SetBool("Court", direction != Vector3.zero);
    }

    // Un petit rayon vers le bas, depuis les pieds : s'il touche quelque chose, on est au sol.
    bool EstAuSol()
    {
        return Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.3f,
                               Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }
}

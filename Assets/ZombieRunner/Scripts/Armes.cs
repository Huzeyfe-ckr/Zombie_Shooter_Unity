using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Les réglages d'UNE arme (on les modifie dans l'Inspector, sur le Joueur).
[System.Serializable]
public class Arme
{
    public string nom = "Pistolet";
    public GameObject modele;           // le modèle 3D tenu en main
    public float delaiEntreTirs = 0.3f;
    public int ballesParTir = 1;        // 7 pour le fusil à pompe
    public float dispersion = 1f;       // en degrés : plus c'est grand, moins c'est précis
    public int degats = 1;              // vies retirées au zombie par balle
    public bool munitionsInfinies = false;
    public int munitions = 0;
    public int munitionsParLoot = 30;   // ce qu'on gagne en ramassant une caisse de munitions
    public float recul = 0.05f;         // l'arme recule de quelques centimètres à chaque tir
    public AudioClip son;
}

// Les armes du joueur : tirer, changer d'arme, lancer des grenades.
// Clic gauche (ou F) : tirer   1 2 3 ou molette : changer d'arme   G : grenade
public class Armes : MonoBehaviour
{
    public Arme[] armes;
    public GameObject prefabBalle;
    public Transform pointDeTir;      // le bout du canon
    public Transform supportArmes;    // l'objet qui porte les modèles d'armes (il recule à chaque tir)
    public Light flashTir;            // petite lumière au bout du canon

    [Header("Grenades")]
    public GameObject prefabGrenade;
    public int grenades = 3;
    public float forceLancer = 14f;

    [Header("Sons et texte")]
    public AudioClip sonChangement;
    public AudioClip sonVide;         // quand il n'y a plus de munitions
    public AudioClip sonLancer;
    public Text texteArme;            // en bas à droite

    int armeActuelle = 0;
    float prochainTir = 0f;
    float recul = 0f;
    Vector3 positionSupport;
    Transform tete;

    void Start()
    {
        tete = GetComponent<Joueur>().tete;
        positionSupport = supportArmes.localPosition;
        ChoisirArme(0);
    }

    void Update()
    {
        if (GameManager.instance.partieFinie) return;

        Keyboard clavier = Keyboard.current;
        Mouse souris = Mouse.current;
        if (clavier == null || souris == null) return;

        // 1. CHANGER D'ARME : touches 1 2 3 (au-dessus des lettres) ou molette
        if (clavier.digit1Key.wasPressedThisFrame) ChoisirArme(0);
        if (clavier.digit2Key.wasPressedThisFrame) ChoisirArme(1);
        if (clavier.digit3Key.wasPressedThisFrame) ChoisirArme(2);
        float molette = souris.scroll.ReadValue().y;
        if (molette > 0f) ChoisirArme((armeActuelle + 1) % armes.Length);
        if (molette < 0f) ChoisirArme((armeActuelle + armes.Length - 1) % armes.Length);

        // 2. TIRER
        bool veutTirer = souris.leftButton.isPressed || clavier.fKey.isPressed;
        if (veutTirer && Time.time >= prochainTir) Tirer();

        // 3. LANCER UNE GRENADE
        if (clavier.gKey.wasPressedThisFrame) LancerGrenade();

        // L'arme revient doucement en place après le recul.
        recul = Mathf.MoveTowards(recul, 0f, Time.deltaTime * 0.5f);
        supportArmes.localPosition = positionSupport + Vector3.back * recul;
    }

    void Tirer()
    {
        Arme arme = armes[armeActuelle];
        prochainTir = Time.time + arme.delaiEntreTirs;

        if (!arme.munitionsInfinies && arme.munitions <= 0)
        {
            AudioSource.PlayClipAtPoint(sonVide, pointDeTir.position); // clic : plus de balles !
            return;
        }

        // On crée une ou plusieurs balles, un peu de travers selon la dispersion.
        for (int i = 0; i < arme.ballesParTir; i++)
        {
            Quaternion ecart = Quaternion.Euler(Random.Range(-arme.dispersion, arme.dispersion),
                                                Random.Range(-arme.dispersion, arme.dispersion), 0f);
            GameObject balle = Instantiate(prefabBalle, pointDeTir.position, pointDeTir.rotation * ecart);
            balle.GetComponent<Balle>().degats = arme.degats;
        }

        if (!arme.munitionsInfinies) arme.munitions--;
        AudioSource.PlayClipAtPoint(arme.son, pointDeTir.position);
        recul = arme.recul;
        flashTir.enabled = true;
        Invoke(nameof(EteindreFlash), 0.05f);
        MettreAJourTexte();
    }

    void EteindreFlash()
    {
        flashTir.enabled = false;
    }

    void ChoisirArme(int numero)
    {
        armeActuelle = numero;
        // On affiche seulement le modèle de l'arme choisie.
        for (int i = 0; i < armes.Length; i++)
            armes[i].modele.SetActive(i == armeActuelle);
        AudioSource.PlayClipAtPoint(sonChangement, pointDeTir.position, 0.6f);
        MettreAJourTexte();
    }

    void LancerGrenade()
    {
        if (grenades <= 0) return;
        grenades--;

        // La grenade part un peu devant les yeux, vers là où on regarde (et un peu vers le haut).
        GameObject grenade = Instantiate(prefabGrenade, tete.position + tete.forward * 0.8f, Random.rotation);
        grenade.GetComponent<Rigidbody>().linearVelocity = tete.forward * forceLancer + Vector3.up * 3f;
        AudioSource.PlayClipAtPoint(sonLancer, tete.position);
        MettreAJourTexte();
    }

    // Appelées par les loots.
    public void AjouterMunitions()
    {
        foreach (Arme arme in armes)
            if (!arme.munitionsInfinies) arme.munitions += arme.munitionsParLoot;
        MettreAJourTexte();
    }

    public void AjouterGrenades(int nombre)
    {
        grenades += nombre;
        MettreAJourTexte();
    }

    void MettreAJourTexte()
    {
        Arme arme = armes[armeActuelle];
        string munitions = arme.munitionsInfinies ? "∞" : arme.munitions.ToString();
        texteArme.text = (armeActuelle + 1) + ". " + arme.nom.ToUpper() + "   " + munitions + "\nGrenades : " + grenades;
    }
}

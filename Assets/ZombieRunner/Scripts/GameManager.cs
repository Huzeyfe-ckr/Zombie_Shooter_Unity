using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Les règles du jeu : compte les zombies tués et les vies, affiche les textes,
// annonce la victoire ou la défaite, et relance la partie avec R.
public class GameManager : MonoBehaviour
{
    public static GameManager instance; // les autres scripts l'appellent avec GameManager.instance

    public int zombiesPourGagner = 30;
    public int vies = 5;
    public int viesMax = 5;    // les trousses de soin ne font pas dépasser ce nombre
    public Text texteInfos;    // en haut à gauche
    public Text texteMessage;  // au milieu de l'écran
    public Text texteLoot;     // petit message quand on ramasse quelque chose
    public RectTransform barreDeVie; // la partie colorée de ma barre de vie (en bas de l'écran)
    public Image flashEcran;   // rouge quand on est touché, vert quand on se soigne
    public AudioClip sonDegat; // quand un zombie nous touche

    public bool partieFinie = false;
    int zombiesTues = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f; // le temps avait été arrêté à la fin de la partie précédente
        texteMessage.text = "Tue " + zombiesPourGagner + " zombies avant qu'ils ne te touchent " + vies + " fois !\n"
                          + "Souris : viser    Clic gauche (ou F) : tirer    G : grenade\n"
                          + "1 2 3 ou molette : changer d'arme\n"
                          + "Z Q S D : bouger    Shift : courir    Espace : sauter\n"
                          + "Tire sur les barils rouges, ramasse ce que lâchent les zombies !";
        texteLoot.text = "";
        Invoke(nameof(EffacerMessage), 6f);
        MettreAJourInfos();
    }

    void Update()
    {
        // R : on recharge la scène pour recommencer.
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        // Le flash de couleur s'efface petit à petit.
        Color couleur = flashEcran.color;
        couleur.a = Mathf.MoveTowards(couleur.a, 0f, Time.unscaledDeltaTime);
        flashEcran.color = couleur;
    }

    public void ZombieTue()
    {
        if (partieFinie) return;
        zombiesTues++;
        MettreAJourInfos();
        if (zombiesTues >= zombiesPourGagner) FinDePartie("VICTOIRE !");
    }

    public void JoueurTouche(int degats)
    {
        if (partieFinie) return;
        vies = Mathf.Max(0, vies - degats);
        flashEcran.color = new Color(1f, 0f, 0f, 0.5f); // écran rouge
        AudioSource.PlayClipAtPoint(sonDegat, Camera.main.transform.position);
        MettreAJourInfos();
        if (vies <= 0) FinDePartie("PERDU !");
    }

    public void AjouterVie()
    {
        if (partieFinie) return;
        vies = Mathf.Min(vies + 1, viesMax);
        flashEcran.color = new Color(0f, 1f, 0f, 0.3f); // écran vert
        MettreAJourInfos();
    }

    // Un petit message qui s'efface tout seul (ex : "+2 grenades").
    public void MessageCourt(string message)
    {
        texteLoot.text = message;
        CancelInvoke(nameof(EffacerMessageCourt));
        Invoke(nameof(EffacerMessageCourt), 1.5f);
    }

    void EffacerMessageCourt()
    {
        texteLoot.text = "";
    }

    void FinDePartie(string titre)
    {
        partieFinie = true;
        texteMessage.text = titre + "\nAppuie sur R pour rejouer";
        Time.timeScale = 0f;                    // tout s'arrête
        Cursor.lockState = CursorLockMode.None; // on rend la souris
        Cursor.visible = true;
    }

    void MettreAJourInfos()
    {
        texteInfos.text = "Zombies tués : " + zombiesTues + " / " + zombiesPourGagner + "\nVies : " + vies + " / " + viesMax;

        // La barre de vie : sa longueur et sa couleur dépendent des vies qui restent (vert = plein, rouge = presque mort).
        float fraction = (float)vies / viesMax;
        barreDeVie.localScale = new Vector3(fraction, 1f, 1f);
        barreDeVie.GetComponent<Image>().color = Color.Lerp(Color.red, Color.green, fraction);
    }

    void EffacerMessage()
    {
        if (!partieFinie) texteMessage.text = "";
    }
}

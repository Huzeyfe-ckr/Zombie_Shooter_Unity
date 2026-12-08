using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Les règles du jeu : compte les zombies tués et les vies, affiche les textes,
// annonce la victoire ou la défaite, et relance la partie avec R.
public class GameManager : MonoBehaviour
{
    public static GameManager instance; // les autres scripts l'appellent avec GameManager.instance

    public int zombiesPourGagner = 20;
    public int vies = 5;
    public Text texteInfos;    // en haut à gauche
    public Text texteMessage;  // au milieu de l'écran
    public Image flashRouge;   // l'écran devient rouge quand on est touché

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
                          + "Souris : viser    Clic gauche (ou F) : tirer\n"
                          + "Z Q S D : bouger    Shift : courir    Espace : sauter";
        Invoke(nameof(EffacerMessage), 5f);
        MettreAJourInfos();
    }

    void Update()
    {
        // R : on recharge la scène pour recommencer.
        if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);

        // Le flash rouge s'efface petit à petit.
        Color couleur = flashRouge.color;
        couleur.a = Mathf.MoveTowards(couleur.a, 0f, Time.unscaledDeltaTime);
        flashRouge.color = couleur;
    }

    public void ZombieTue()
    {
        if (partieFinie) return;
        zombiesTues++;
        MettreAJourInfos();
        if (zombiesTues >= zombiesPourGagner) FinDePartie("VICTOIRE !");
    }

    public void JoueurTouche()
    {
        if (partieFinie) return;
        vies--;
        flashRouge.color = new Color(1f, 0f, 0f, 0.5f); // écran rouge
        MettreAJourInfos();
        if (vies <= 0) FinDePartie("PERDU !");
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
        texteInfos.text = "Zombies tués : " + zombiesTues + " / " + zombiesPourGagner + "\nVies : " + vies;
    }

    void EffacerMessage()
    {
        if (!partieFinie) texteMessage.text = "";
    }
}

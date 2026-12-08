using UnityEngine;

// Un objet à ramasser (lâché par les zombies, ou trousse de soin qui apparaît sur la carte).
// Il tourne et flotte. Si le joueur le touche, il reçoit son bonus.
public class Loot : MonoBehaviour
{
    public enum Type { Soin, Munitions, Grenades }

    public Type type;
    public AudioClip son;
    public float dureeDeVie = 20f; // il disparaît si personne ne le prend

    float hauteurDeDepart;

    void Start()
    {
        hauteurDeDepart = transform.position.y;
        Destroy(gameObject, dureeDeVie);
    }

    void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
        Vector3 position = transform.position;
        position.y = hauteurDeDepart + Mathf.Sin(Time.time * 3f) * 0.15f; // il monte et descend
        transform.position = position;
    }

    void OnTriggerEnter(Collider autre)
    {
        if (!autre.CompareTag("Player")) return;

        Armes armes = autre.GetComponent<Armes>();
        if (type == Type.Soin)
        {
            GameManager.instance.AjouterVie();
            GameManager.instance.MessageCourt("+1 vie");
        }
        else if (type == Type.Munitions)
        {
            armes.AjouterMunitions();
            GameManager.instance.MessageCourt("+ munitions");
        }
        else if (type == Type.Grenades)
        {
            armes.AjouterGrenades(2);
            GameManager.instance.MessageCourt("+2 grenades");
        }

        AudioSource.PlayClipAtPoint(son, transform.position);
        Destroy(gameObject);
    }
}

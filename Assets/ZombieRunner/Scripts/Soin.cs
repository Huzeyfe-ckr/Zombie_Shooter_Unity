using UnityEngine;

// Une trousse de soin : elle tourne sur elle-même. Si le joueur la touche, il gagne une vie.
public class Soin : MonoBehaviour
{
    public AudioClip sonSoin;
    public float dureeDeVie = 20f; // elle disparaît si personne ne la prend

    void Start()
    {
        Destroy(gameObject, dureeDeVie);
    }

    void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider autre)
    {
        if (autre.CompareTag("Player"))
        {
            GameManager.instance.AjouterVie();
            AudioSource.PlayClipAtPoint(sonSoin, transform.position);
            Destroy(gameObject);
        }
    }
}

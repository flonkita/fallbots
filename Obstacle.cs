using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Tooltip("Durée de l'étourdissement en secondes")]
    [SerializeField] private float _stunDuration = 1.5f;

    [Tooltip("Force de recul appliquée au joueur")]
    [SerializeField] private Vector3 _knockbackForce = new Vector3(0, 10, -20);

    private void OnTriggerEnter(Collider col)
    {
        // Au lieu de Player.Owner, on récupère le script Player du personnage qui a touché
        Player hitPlayer = col.GetComponent<Player>();

        if (hitPlayer != null)
        {
            Debug.Log($"{hitPlayer.name} a été assommé !");

            // On déclenche l'état Stunned
            hitPlayer.Stun(_stunDuration);

            // Bonus : On peut utiliser ta méthode AddExtraForce pour l'éjecter !
            hitPlayer.AddExtraForce(_knockbackForce, false, 0.5f);
        }
    }
}
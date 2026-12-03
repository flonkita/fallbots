using System.Collections;
using UnityEngine;

public class Death : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Temps en secondes avant la réapparition du joueur")]
    [SerializeField] private float _respawnDelay = 2f;

    private void OnTriggerEnter(Collider col)
    {
        Player hitPlayer = col.GetComponent<Player>();

        // On vérifie que le joueur existe ET qu'il n'est pas DÉJÀ en train de mourir
        if (hitPlayer != null && hitPlayer.State.CurrentState != Player.PlayerState.Eliminated)
        {
            // On lance le minuteur !
            StartCoroutine(HandleDeathSequence(hitPlayer));
        }
    }

    private IEnumerator HandleDeathSequence(Player player)
    {
        // 1. On déclenche l'état de mort (l'animation se lance ici)
        player.Eliminate();
        Debug.Log($"{player.gameObject.name} est tombé ! Repop dans {_respawnDelay} secondes...");

        // 2. On attend sagement pendant X secondes
        yield return new WaitForSeconds(_respawnDelay);

        // 3. Le temps est écoulé, on le téléporte au début
        player.Respawn();
    }
}
using UnityEngine;

public class Goal : MonoBehaviour
{
    private bool _isLevelFinished = false;

    private void OnTriggerEnter(Collider col)
    {
        if (_isLevelFinished) return;

        Player winningPlayer = col.GetComponent<Player>();

        if (winningPlayer != null && winningPlayer.State.CurrentState != Player.PlayerState.Winner)
        {
            _isLevelFinished = true;

            // Le joueur fait son emote de victoire
            winningPlayer.Win();

            // On prévient le GameManager d'arrêter le chrono et de gérer la fin du niveau !
            if (GameManager.Instance != null)
            {
                GameManager.Instance.EndLevel();
            }
        }
    }
}
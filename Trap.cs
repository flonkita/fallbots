using UnityEngine;

public class Trap : MonoBehaviour
{
    [Tooltip("Durée de l'étourdissement en secondes")]
    [SerializeField] private float _stunDuration = 1.5f;
    private void OnTriggerEnter(Collider col)
    {
        if (Player.Owner && col.gameObject == Player.Owner.gameObject)
        {
            Debug.Log("Player is Stuck on a Trap !");
            Player.Owner.Stun(_stunDuration);
            Debug.Log("Player freed himself from the Trap !");
        }
    }
}

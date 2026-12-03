using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FragilePlatform : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Est-ce que cette plateforme est un piège qui va tomber ?")]
    [SerializeField] private bool _isTrap = true;

    [Tooltip("Délai en secondes avant que la plateforme ne tombe")]
    [SerializeField] private float _fallDelay = 0.5f;

    [Tooltip("Couleur de la plateforme quand le piège est activé (Alerte)")]
    [SerializeField] private Color _warningColor = Color.red;

    private Rigidbody _rb;
    private Renderer _renderer;
    private bool _isTriggered = false;

    private void Start()
    {
        // On récupère les composants nécessaires
        _rb = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();

        // Sécurité : si la plateforme n'a pas de Renderer, on le signale
        if (_renderer == null)
        {
            Debug.LogError($"Veuillez ajouter un composant Renderer (MeshRenderer) sur {gameObject.name} ou son script ne pourra pas changer sa couleur !");
        }

        // Configuration initiale de la physique
        _rb.isKinematic = true;
    }

    // CHANGEMENT ICI : On utilise un Trigger doux pour une détection fiable avec le CharacterController
    private void OnTriggerEnter(Collider col)
    {
        // Si la plateforme est déjà activée, ou si ce n'est pas un piège, on ne fait rien
        if (_isTriggered || !_isTrap) return;

        // On vérifie si c'est bien le Player qui a pénétré dans la zone d'alerte
        Player hitPlayer = col.GetComponent<Player>();

        if (hitPlayer != null)
        {
            _isTriggered = true;
            StartCoroutine(FallSequence());
        }
    }

    private IEnumerator FallSequence()
    {
        // --- 1. Alerte Visuelle Immédiate ---
        if (_renderer != null)
        {
            // On change la couleur instantanément pour prévenir le joueur
            _renderer.material.color = _warningColor;
        }

        // --- 2. Le petit délai de tension ---
        yield return new WaitForSeconds(_fallDelay);

        // --- 3. La chute physique ---
        // On désactive le mode Kinematic : la gravité s'applique
        _rb.isKinematic = false;

        // --- 4. Nettoyage ---
        // On détruit l'objet après 4 secondes pour ne pas encombrer le niveau
        Destroy(gameObject, 4f);
    }
}
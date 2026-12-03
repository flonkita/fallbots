using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))] // S'assure qu'il y a bien un Rigidbody sur l'objet
public class FallingPlatform : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Est-ce que cette plateforme est un piège qui va tomber ?")]
    [SerializeField] private bool _isTrap = true;

    [Tooltip("Délai en secondes avant la chute de la plateforme")]
    [SerializeField] private float _fallDelay = 0.5f;

    [Tooltip("Couleur de la plateforme quand le piège est activé (Alerte)")]
    [SerializeField] private Color _warningColor = Color.red;

    private Rigidbody _rb;
    private bool _isTriggered = false;
    private Renderer _renderer;

    private void Start()
    {
        // On récupère le Rigidbody et on s'assure qu'il ne tombe pas tout de suite
        _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = true;
        _renderer = GetComponent<Renderer>();
    }

    // On utilise OnCollisionEnter car la plateforme est un sol solide, pas un Trigger invisible
    private void OnTriggerEnter(Collider col)
    {
        // Si la plateforme est déjà en train de tomber, ou si ce n'est pas un piège, on s'arrête là
        if (_isTriggered || !_isTrap) return;

        // On vérifie si c'est bien le Player qui a atterri dessus
        Player hitPlayer = col.gameObject.GetComponent<Player>();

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

        Debug.Log($"La plateforme {gameObject.name} va s'effondrer !");

        // 1. On attend le petit délai (le temps que le joueur comprenne son erreur...)
        yield return new WaitForSeconds(_fallDelay);

        // 2. On désactive le mode Kinematic : la gravité reprend ses droits et la plateforme tombe !
        _rb.isKinematic = false;

        // 3. Optionnel : On détruit la plateforme après 4 secondes pour nettoyer la mémoire
        Destroy(gameObject, 4f);
    }
}
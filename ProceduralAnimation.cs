using UnityEngine;

public class ProceduralAnimation : MonoBehaviour
{
    [System.Serializable]
    public class Settings
    {
        [Header("Animation Settings")]
        [Tooltip("Vitesse de déplacement du bloc")]
        public float Speed = .9f;

        [Tooltip("Position cible relative au bloc")]
        public Vector3 TargetOffset = new Vector3(0, 0, 4);

        [Tooltip("Rotation cible relative au bloc")]
        public Vector3 RotateOffset = new Vector3(0, 90, 0);

        [Tooltip("Scale cible relatif")]
        public Vector3 ScaleOffset = Vector3.zero;

        [Tooltip("Courbe de mouvement (contrôle l'accélération et le ralentissement)")]
        // On initialise avec une courbe "Ease In-Out" par défaut (départ et arrivée en douceur)
        public AnimationCurve movementCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);
    }

    public Settings animSettings;
    public AnimationType currentAnimationType = AnimationType.Boomerang;

    [System.Serializable]
    public enum AnimationType
    {
        Single,
        Loop,
        Boomerang
    }

    private Vector3 startPosition;
    private Vector3 targetPosition;

    private Quaternion startRotation;
    private Quaternion targetRotation;

    private Vector3 startScale;
    private Vector3 targetScale;

    private Vector3 targetOffset;


    private float progressTimer = 0f;

    void Start()
    {
        // Position
        startPosition = transform.position;
        targetPosition = startPosition + animSettings.TargetOffset;

        // Rotation
        startRotation = transform.rotation;
        targetRotation = startRotation * Quaternion.Euler(animSettings.RotateOffset);

        // Scale
        startScale = transform.localScale;
        targetScale = startScale + animSettings.ScaleOffset;
    }

    void Update()
    {
        if (currentAnimationType == AnimationType.Single && progressTimer >= 1f)
            return;

        progressTimer += Time.deltaTime * animSettings.Speed;

        
        float linearTime = 0f;

        switch (currentAnimationType)
        {
            case AnimationType.Single:
                linearTime = Mathf.Clamp01(progressTimer);
                break;
            case AnimationType.Loop:
                linearTime = progressTimer % 1f;
                break;
            case AnimationType.Boomerang:
                linearTime = Mathf.PingPong(progressTimer, 1f);
                break;
        }

        // C'est ici que la magie opère ! 
        // On passe notre temps linéaire dans la courbe pour obtenir une valeur "organique"
        float curvedEvaluate = animSettings.movementCurve.Evaluate(linearTime);

        // On applique les transformations
        transform.position = Vector3.Lerp(startPosition, targetPosition, curvedEvaluate);
        transform.rotation = Quaternion.Lerp(startRotation, targetRotation, curvedEvaluate);
        transform.localScale = Vector3.Lerp(startScale, targetScale, curvedEvaluate);
    }
}
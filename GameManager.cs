using UnityEngine;
using TMPro; // Indispensable pour utiliser TextMeshPro
using UnityEngine.SceneManagement; // Pour charger le niveau suivant

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Level Data")]
    public float levelTimer = 0f;
    public bool isTimerRunning = false;

    [Header("UI References")]
    [Tooltip("Le texte à l'écran qui affiche le chrono pendant qu'on joue")]
    public TextMeshProUGUI timerText;

    [Tooltip("Le panneau (fond gris/transparent) de l'écran de victoire")]
    public GameObject victoryPanel;

    [Tooltip("Le texte sur l'écran de victoire qui affiche le temps final")]
    public TextMeshProUGUI finalTimeText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // On s'assure que l'écran de victoire est caché au début du niveau
        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        StartTimer();
    }

    private void Update()
    {
        if (isTimerRunning)
        {
            levelTimer += Time.deltaTime;

            // On met à jour l'affichage du chrono à chaque frame si on a bien assigné le texte
            if (timerText != null)
            {
                timerText.text = FormatTime(levelTimer);
            }
        }
    }

    public void StartTimer()
    {
        levelTimer = 0f;
        isTimerRunning = true;
    }

    public void EndLevel()
    {
        isTimerRunning = false;
        string finalTime = FormatTime(levelTimer);
        Debug.Log($"🎉 NIVEAU TERMINÉ ! Temps final : {finalTime}");

        // --- Affichage de l'UI de Victoire ---

        // On cache le petit chrono du jeu
        if (timerText != null) timerText.gameObject.SetActive(false);

        // On affiche le grand panneau de victoire
        if (victoryPanel != null) victoryPanel.SetActive(true);

        // On inscrit le score final sur l'écran
        if (finalTimeText != null) finalTimeText.text = $"Temps : {finalTime}";
    }

    // Méthode appelée quand le joueur cliquera sur le bouton "Niveau Suivant"
     public void LoadNextLevel()
    {
        // Charge la scène suivante dans la file d'attente du Build Settings
        // int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        //SceneManager.LoadScene(currentSceneIndex + 1);
    }

    public string FormatTime(float timeInSeconds)
    {
        int minutes = (int)(timeInSeconds / 60f);
        int seconds = (int)(timeInSeconds % 60f);
        int milliseconds = (int)((timeInSeconds * 100f) % 100f);
        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }

    public void LoadMainMenu()
    {
        // Charge la scène du menu. 
        // Assure-toi que le nom entre guillemets correspond EXACTEMENT au nom de ta scène Menu
        SceneManager.LoadScene("Menu");
    }
}
using System.Linq;
using UnityEngine;

public class PlayerVisual : MonoBehaviour
{
    [System.Serializable]
    private class Customization
    {
        [ColorUsage(false, true)] public Color[] Colors;

        // On stocke l'index de l'accessoire choisi
        public int SelectedSkinIndex = 0;
    }

    [System.Serializable]
    private class References
    {
        public Player Player;
        public Animator Anim;
        public Renderer[] Renderers;
        public Material[] Materials;

        [Tooltip("Glisse ici tous les accessoires enfants de ton personnage")]
        public GameObject[] Skins;
    }

    [System.Serializable]
    private class PlayerAnimationStateMapper
    {
        public Player.PlayerState PlayerState;
        public string AnimatorState;
        public string BlockingState;
        public string Trigger;
    }

    [SerializeField]
    private Customization _customization;

    [SerializeField]
    private References _references;

    [SerializeField]
    private PlayerAnimationStateMapper[] _playerAnimationStateMapper;

    private const string PP_CUSTOM = "CustomPlayer";

    void Start()
    {
        LoadCustom();
    }

    void Update()
    {
        UpdateAnimation();
    }

    public void RandomizeCustom()
    {
        // Randomisation des Couleurs 
        float hueShift = Random.Range(0f, 360f);
        _customization.Colors = new Color[_references.Materials.Length];

        for (int i = 0; i < _customization.Colors.Length; i++)
        {
            Material mat = _references.Materials[i];
            Color col = mat.color;
            if (mat.IsKeywordEnabled("_EMISSION"))
                col = mat.GetColor("_EmissionColor");
            col = ShiftHue(col, hueShift);
            _customization.Colors[i] = col;
        }

        // Randomisation du Skin 
        if (_references.Skins != null && _references.Skins.Length > 0)
        {
            // On inclut -1 dans le tirage au sort si tu veux que parfois le perso n'ait aucun accessoire
            // (Si tu veux TOUJOURS un accessoire, mets Random.Range(0, _references.Skins.Length))
            _customization.SelectedSkinIndex = Random.Range(-1, _references.Skins.Length);
        }

        SetCustom();
        SaveCustom();
    }

    private void SetCustom()
    {
        // Application des Couleurs
        foreach (Renderer rend in _references.Renderers)
        {
            foreach (Material mat in rend.materials)
            {
                Material sourceMat = _references.Materials.FirstOrDefault(m => mat.name.StartsWith(m.name));

                if (sourceMat)
                {
                    Color col = _customization.Colors[System.Array.IndexOf(_references.Materials, sourceMat)];

                    if (!mat.IsKeywordEnabled("_EMISSION"))
                        mat.color = col;
                    else
                        mat.SetColor("_EmissionColor", col);
                }
            }
        }

        // Application du Skin 
        if (_references.Skins != null)
        {
            for (int i = 0; i < _references.Skins.Length; i++)
            {
                if (_references.Skins[i] != null)
                {
                    // Active uniquement le skin qui correspond à l'index sélectionné, désactive les autres
                    bool isSelected = (i == _customization.SelectedSkinIndex);
                    _references.Skins[i].SetActive(isSelected);
                }
            }
        }
    }

    private void LoadCustom()
    {
        if (!PlayerPrefs.HasKey(PP_CUSTOM))
            return;

        string json = PlayerPrefs.GetString(PP_CUSTOM);
        _customization = JsonUtility.FromJson<Customization>(json);

        SetCustom();
    }

    private void SaveCustom()
    {
        string json = JsonUtility.ToJson(_customization);
        PlayerPrefs.SetString(PP_CUSTOM, json);
    }

    private void UpdateAnimation()
    {
        if (!_references.Player)
            return;

        if (_references.Anim.IsInTransition(0))
            return;

        AnimatorStateInfo currentState = _references.Anim.GetCurrentAnimatorStateInfo(0);
        AnimatorStateInfo nextState = _references.Anim.GetNextAnimatorStateInfo(0);

        PlayerAnimationStateMapper currentStateMapper = _playerAnimationStateMapper.FirstOrDefault(m => m.PlayerState == _references.Player.State.CurrentState);

        if (currentStateMapper != null &&
            !currentState.IsName(currentStateMapper.AnimatorState) &&
            !nextState.IsName(currentStateMapper.AnimatorState) &&
            !currentState.IsName(currentStateMapper.BlockingState))
        {
            _references.Anim.SetTrigger(currentStateMapper.Trigger);
        }

        switch (_references.Player.State.CurrentState)
        {
            case Player.PlayerState.Idle:
            case Player.PlayerState.Moving:
                _references.Anim.SetFloat("move", _references.Player.State.HorizontalVelocity.magnitude);
                break;
        }
    }

    public static Color ShiftHue(Color color, float hueShift)
    {
        Color.RGBToHSV(color, out float h, out float s, out float v);
        h += hueShift / 360f;
        h = Mathf.Repeat(h, 1f);
        Color result = Color.HSVToRGB(h, s, v);
        result.a = color.a;
        return result;
    }
}
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class VictoryTrigger : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private UIDocument _uiDocument;
    [SerializeField] private VisualTreeAsset _victoryUxml;
    [SerializeField] private VisualTreeAsset _creditsUxml;
    [SerializeField] private Texture2D _endingImage;
    [SerializeField] private string _mainMenuSceneName = "MainMenuScene";
    [SerializeField] private float _fadeDuration = 1.5f;

    private bool _triggered;

    private void Awake()
    {
        if (_uiDocument != null) _uiDocument.enabled = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_triggered || !other.CompareTag("Player")) return;

        if (_uiDocument == null || _victoryUxml == null)
        {
            Debug.LogError("VictoryTrigger: Arraste o objeto com UIDocument e o VictoryUxml no Inspector!", this);
            return;
        }

        _triggered = true;
        StartCoroutine(ShowVictoryRoutine());
    }

    private IEnumerator ShowVictoryRoutine()
    {
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;

        _uiDocument.enabled = true;
        SetupVictoryUI();

        var root = _uiDocument.rootVisualElement;
        var container = root.Q<VisualElement>("screen-container");
        var art = root.Q<VisualElement>("ending-art");

        float elapsed = 0f;
        while (elapsed < _fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / _fadeDuration;

            if (container != null)
                container.style.opacity = Mathf.Lerp(0f, 1f, t);

            if (art != null)
            {
                float s = Mathf.Lerp(1.04f, 1.0f, t);
                art.style.scale = new Scale(new Vector2(s, s));
            }

            yield return null;
        }

        if (container != null) container.style.opacity = 1f;
        if (art != null) art.style.scale = new Scale(Vector2.one);

        Time.timeScale = 0f;
    }

    private void SetupVictoryUI()
    {
        _uiDocument.visualTreeAsset = _victoryUxml;
        var root = _uiDocument.rootVisualElement;

        var art = root.Q<VisualElement>("ending-art");
        if (art != null && _endingImage != null)
        {
            art.style.backgroundImage = new StyleBackground(_endingImage);
        }

        var btnCredits = root.Q<Button>("btn-credits");
        var btnMainMenu = root.Q<Button>("btn-main-menu");

        if (btnCredits != null) btnCredits.clicked += OpenCredits;
        if (btnMainMenu != null) btnMainMenu.clicked += LoadMainMenu;
    }

    private void OpenCredits()
    {
        if (_creditsUxml == null) return;

        _uiDocument.visualTreeAsset = _creditsUxml;
        var backBtn = _uiDocument.rootVisualElement.Q<Button>("btn-back");
        if (backBtn != null)
        {
            backBtn.clicked += SetupVictoryUI;
        }
    }

    private void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_mainMenuSceneName);
    }
}
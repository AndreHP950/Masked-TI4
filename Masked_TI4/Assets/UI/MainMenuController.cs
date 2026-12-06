using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using UnityEngine.Audio;

public class MainMenuController : MonoBehaviour
{
    [Header("Arquivos UXML das Telas")]
    [SerializeField] private VisualTreeAsset _startScreenUxml;
    [SerializeField] private VisualTreeAsset _optionsScreenUxml;
    [SerializeField] private VisualTreeAsset _settingsScreenUxml;
    [SerializeField] private VisualTreeAsset _creditsScreenUxml;

    [Header("Config de Gameplay")]
    [SerializeField] private string _gameplaySceneName = "GameplayScene";

    [SerializeField] private AudioMixer _audioMixer;

    private UIDocument _uiDocument;
    private VisualElement _screenContainer;
    private bool _isTransitioning = false;
    private bool _isInStartScreen = true;

    private void Awake()
    {
        _uiDocument = GetComponent<UIDocument>();

    }

    private void Start()
    {
        LoadStartScreen();
        
    }

    private void Update()
    {
        if (_isInStartScreen && !_isTransitioning && Input.anyKeyDown)
        {
            StartCoroutine(SmoothTransitionToOptions());
        }
    }

    private void LoadStartScreen()
    {
        if (_startScreenUxml == null) return;

        _isInStartScreen = true;
        _uiDocument.visualTreeAsset = _startScreenUxml;

        var root = _uiDocument.rootVisualElement;
        _screenContainer = root.Q<VisualElement>("screen-container");

        root.RegisterCallback<PointerDownEvent>(evt =>
        {
            if (_isInStartScreen && !_isTransitioning)
            {
                StartCoroutine(SmoothTransitionToOptions());
            }
        });
    }

    private IEnumerator SmoothTransitionToOptions()
    {
        _isTransitioning = true;

        yield return FadeScreen(1f, 0f, 0.4f);

        LoadOptionsMenu();

        yield return FadeScreen(0f, 1f, 0.5f);

        _isTransitioning = false;
    }

    private void LoadOptionsMenu()
    {
        if (_optionsScreenUxml == null) return;

        _isInStartScreen = false;
        _uiDocument.visualTreeAsset = _optionsScreenUxml;

        var root = _uiDocument.rootVisualElement;
        _screenContainer = root.Q<VisualElement>("screen-container");

        var btnStart = root.Q<Button>("btn-start");
        var btnSettings = root.Q<Button>("btn-settings");
        var btnCredits = root.Q<Button>("btn-credits");
        var btnQuit = root.Q<Button>("btn-quit");

        if (btnStart != null) btnStart.clicked += () => OnOptionClicked(_gameplaySceneName);
        if (btnSettings != null) btnSettings.clicked += OnSettingsClicked;
        if (btnCredits != null) btnCredits.clicked += OnCreditsClicked;
        if (btnQuit != null) btnQuit.clicked += OnQuitClicked;
    }

    private void OnOptionClicked(string sceneName)
    {
        if (_isTransitioning) return;
        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private void OnSettingsClicked()
    {
        if (_isTransitioning) return;
        StartCoroutine(OpenSettingsRoutine());
    }

    private IEnumerator OpenSettingsRoutine()
    {
        _isTransitioning = true;
        yield return FadeScreen(1f, 0f, 0.3f);

        _uiDocument.visualTreeAsset = _settingsScreenUxml;
        var root = _uiDocument.rootVisualElement;
        _screenContainer = root.Q<VisualElement>("screen-container");

        // Volume Geral (Master)
        var slider = root.Q<Slider>("volume-slider");

        if (slider != null)
        {
            slider.value = AudioListener.volume;

            slider.RegisterValueChangedCallback(evt =>
            {
                AudioListener.volume = evt.newValue;

                PlayerPrefs.SetFloat("Master", evt.newValue);
                PlayerPrefs.Save();
            });
        }

        // Volume da Música (AudioMixer)
        var music_slider = root.Q<Slider>("music-slider");

        if (music_slider != null && _audioMixer != null)
        {
            float savedMusic = PlayerPrefs.GetFloat("Music", 0.7f);

            music_slider.value = savedMusic;

            _audioMixer.SetFloat("Music",
                Mathf.Log10(Mathf.Max(savedMusic, 0.0001f)) * 20f);

            music_slider.RegisterValueChangedCallback(evt =>
            {
                float value = Mathf.Clamp(evt.newValue, 0.0001f, 1f);

                _audioMixer.SetFloat("Music", Mathf.Log10(value) * 20f);

                PlayerPrefs.SetFloat("Music", value);
                PlayerPrefs.Save();
            });
        }

        // Volume dos Efeitos Sonoros (SFX)
        var sfx_slider = root.Q<Slider>("sfx-slider");

        if (sfx_slider != null && _audioMixer != null)
        {
            float savedSFX = PlayerPrefs.GetFloat("SFX", 0.7f);

            sfx_slider.value = savedSFX;

            _audioMixer.SetFloat("SFX",
                Mathf.Log10(Mathf.Max(savedSFX, 0.0001f)) * 20f);

            sfx_slider.RegisterValueChangedCallback(evt =>
            {
                float value = Mathf.Clamp(evt.newValue, 0.0001f, 1f);

                _audioMixer.SetFloat("SFX", Mathf.Log10(value) * 20f);

                PlayerPrefs.SetFloat("SFX", value);
                PlayerPrefs.Save();
            });
        }

        var btnBack = root.Q<Button>("btn-back");
        if (btnBack != null)
        {
            btnBack.clicked += () => StartCoroutine(BackToOptionsRoutine());
        }

        yield return FadeScreen(0f, 1f, 0.3f);
        _isTransitioning = false;
    }

    private IEnumerator BackToOptionsRoutine()
    {
        _isTransitioning = true;
        yield return FadeScreen(1f, 0f, 0.3f);
        LoadOptionsMenu();
        yield return FadeScreen(0f, 1f, 0.3f);
        _isTransitioning = false;
    }

    private void OnCreditsClicked()
    {
        if (_isTransitioning || _creditsScreenUxml == null) return;
        StartCoroutine(OpenSubMenuRoutine(_creditsScreenUxml, null));
    }

    private IEnumerator OpenSubMenuRoutine(VisualTreeAsset targetUxml, System.Action setupAction)
    {
        _isTransitioning = true;
        yield return FadeScreen(1f, 0f, 0.3f);

        _uiDocument.visualTreeAsset = targetUxml;
        var root = _uiDocument.rootVisualElement;
        _screenContainer = root.Q<VisualElement>("screen-container");

        setupAction?.Invoke();

        var btnBack = root.Q<Button>("btn-back");
        if (btnBack != null)
        {
            btnBack.clicked += () => StartCoroutine(BackToOptionsRoutine());
        }

        yield return FadeScreen(0f, 1f, 0.3f);
        _isTransitioning = false;
    }

    private void OnQuitClicked()
    {
        if (_isTransitioning) return;
        StartCoroutine(QuitGameRoutine());
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        _isTransitioning = true;
        yield return FadeScreen(1f, 0f, 0.6f);


        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    private IEnumerator QuitGameRoutine()
    {
        _isTransitioning = true;
        yield return FadeScreen(1f, 0f, 0.6f);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private IEnumerator FadeScreen(float startAlpha, float endAlpha, float duration)
    {
        if (_screenContainer != null)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                _screenContainer.style.opacity = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);
                yield return null;
            }
            _screenContainer.style.opacity = endAlpha;
        }
    }
}
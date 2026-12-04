
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FullscreenEffectController : MonoBehaviour
{
    public static FullscreenEffectController instance;

    [Header("Renderer Feature")]
    [SerializeField]
    private string rendererFeatureName = "FullScreenPassRendererFeature";

    private FullScreenPassRendererFeature renderFeature;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        FindRendererFeature();
    }

    private void FindRendererFeature()
    {
        if (GameController.instance == null)
        {
            Debug.LogError("GameController não encontrado!");
            return;
        }

        var data = GameController.instance.data;

        if (data == null)
        {
            Debug.LogError("Renderer Data não encontrado!");
            return;
        }

        foreach (var feature in data.rendererFeatures)
        {
            if (feature == null) continue;

            Debug.Log("Feature encontrada: " + feature.name);

            if (feature.name == rendererFeatureName)
            {
                renderFeature = feature as FullScreenPassRendererFeature;

                if (renderFeature == null)
                {
                    Debug.LogError("A Feature encontrada não é FullScreenPassRendererFeature!");
                    return;
                }

                Debug.Log("Full Screen Pass encontrado!");
                return;
            }
        }

        Debug.LogError("Full Screen Pass não encontrado!");
    }

    public void UpdateFullscreenEffect(float value, Material material)
    {
        if (renderFeature == null)
        {
            Debug.LogWarning("Renderer Feature ainda não foi encontrada!");
            return;
        }

        if (material != null)
            renderFeature.passMaterial = material;

        if (value >= 1.5f)
        {
            renderFeature.SetActive(true);
        }
        else
        {
            renderFeature.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (instance == this)
            instance = null;
    }
}

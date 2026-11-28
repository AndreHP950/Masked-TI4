using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class TimeTravelManager : MonoBehaviour
{
    public enum TimePeriod
    {
        Future,
        SuperFuture
    }

    public static TimeTravelManager Instance { get; private set; }

    public static event Action<TimePeriod> OnTimePeriodChanged;

    [Header("Period Environments")]
    [SerializeField] private GameObject futureEnvironment;
    [SerializeField] private GameObject superFutureEnvironment;

    [Header("Post-Processing")]
    [SerializeField] private Volume globalVolume;
    [SerializeField] private VolumeProfile futureVolumeProfile;
    [SerializeField] private VolumeProfile superFutureVolumeProfile;
    [SerializeField] private float transitionDuration = 0.25f;

    [Header("Optional Lighting & Skybox")]
    [SerializeField] private Material futureSkybox;
    [SerializeField] private Material superFutureSkybox;
    [SerializeField] private Light futureDirectionalLight;
    [SerializeField] private Light superFutureDirectionalLight;

    [Header("Input & Rules")]
    [SerializeField] private TimePeriod startingPeriod = TimePeriod.Future;
    [SerializeField] private bool useLeftMouseClick = true;
    [SerializeField] private float swapCooldown = 0.15f;

    private TimePeriod currentPeriod;
    private int lockCounter = 0;
    private float lastSwapTime = -10f;
    private Coroutine transitionRoutine;

    public TimePeriod CurrentPeriod => currentPeriod;
    public bool CanTravel => lockCounter <= 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        SetPeriodImmediate(startingPeriod);
    }

    private void Update()
    {
        if (!useLeftMouseClick) return;

        if (Input.GetMouseButtonDown(0))
        {
            TryTogglePeriod();
        }
    }

    // Optional callback for Unity's New Input System (PlayerInput component)
    public void OnTimeTravelInput(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TryTogglePeriod();
        }
    }

    public void TryTogglePeriod()
    {
        if (!CanTravel)
        {
            Debug.Log("[TimeTravelManager] Time travel is currently locked.");
            return;
        }

        if (Time.time - lastSwapTime < swapCooldown)
            return;

        lastSwapTime = Time.time;

        TimePeriod nextPeriod = (currentPeriod == TimePeriod.Future)
            ? TimePeriod.SuperFuture
            : TimePeriod.Future;

        SetPeriod(nextPeriod);
    }

    public void SetPeriod(TimePeriod targetPeriod)
    {
        if (currentPeriod == targetPeriod) return;

        currentPeriod = targetPeriod;
        ApplyEnvironmentState(targetPeriod);

        if (transitionRoutine != null)
            StopCoroutine(transitionRoutine);

        transitionRoutine = StartCoroutine(TransitionVisualsRoutine(targetPeriod));
        OnTimePeriodChanged?.Invoke(currentPeriod);
    }

    public void SetPeriodImmediate(TimePeriod targetPeriod)
    {
        currentPeriod = targetPeriod;
        ApplyEnvironmentState(targetPeriod);

        if (globalVolume != null)
        {
            globalVolume.profile = (targetPeriod == TimePeriod.Future)
                ? futureVolumeProfile
                : superFutureVolumeProfile;
            globalVolume.weight = 1f;
        }

        OnTimePeriodChanged?.Invoke(currentPeriod);
    }

    private void ApplyEnvironmentState(TimePeriod period)
    {
        bool isFuture = period == TimePeriod.Future;

        if (futureEnvironment != null)
            futureEnvironment.SetActive(isFuture);

        if (superFutureEnvironment != null)
            superFutureEnvironment.SetActive(!isFuture);

        if (futureDirectionalLight != null)
            futureDirectionalLight.enabled = isFuture;

        if (superFutureDirectionalLight != null)
            superFutureDirectionalLight.enabled = !isFuture;

        Material targetSkybox = isFuture ? futureSkybox : superFutureSkybox;
        if (targetSkybox != null)
        {
            RenderSettings.skybox = targetSkybox;
            DynamicGI.UpdateEnvironment();
        }
    }

    private IEnumerator TransitionVisualsRoutine(TimePeriod targetPeriod)
    {
        if (globalVolume == null) yield break;

        VolumeProfile targetProfile = (targetPeriod == TimePeriod.Future)
            ? futureVolumeProfile
            : superFutureVolumeProfile;

        if (targetProfile == null || transitionDuration <= 0f)
        {
            globalVolume.profile = targetProfile;
            globalVolume.weight = 1f;
            yield break;
        }

        float halfDuration = transitionDuration * 0.5f;
        float elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            globalVolume.weight = Mathf.Lerp(1f, 0f, elapsed / halfDuration);
            yield return null;
        }

        globalVolume.profile = targetProfile;

        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            globalVolume.weight = Mathf.Lerp(0f, 1f, elapsed / halfDuration);
            yield return null;
        }

        globalVolume.weight = 1f;
        transitionRoutine = null;
    }

    public void LockTravel()
    {
        lockCounter++;
    }

    public void UnlockTravel()
    {
        lockCounter = Mathf.Max(0, lockCounter - 1);
    }

    public void ResetTravelLocks()
    {
        lockCounter = 0;
    }
}
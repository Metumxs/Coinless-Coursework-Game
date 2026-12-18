using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the transitions between scenes. Used by the SceneLoadingManager.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class TransitionsControllerUI : MonoBehaviour
{
    private static TransitionsControllerUI _instance;
    public static TransitionsControllerUI Instance => _instance;

    [SerializeField] private float _fadeInDuration = 0.33f;
    [SerializeField] private float _fadeOutDuration = 0.33f;
    [SerializeField] private float _specialFadeDuration = 0.1f;
    [SerializeField] private float _gameStartFadeDuration = 1f;
    [SerializeField] private AnimationCurve _fadeCurve = AnimationCurve.Linear(0, 0, 1, 1);

    private CanvasGroup canvasGroup;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        DontDestroyOnLoad(gameObject);
        
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = false;
    }
    
    private void Start()
    {
        Debug.Log("TransitionsControllerUI Start");
        StartCoroutine(FadeIn(shouldUseSpecialFadeDuration: false, fadeDurationOverride: _gameStartFadeDuration)); // Initial fade-in
    }
    
    private IEnumerator FadeRoutine(float startAlpha, float targetAlpha, float fadeDuration, bool isFadeIn)
    {
        // Trigger event at the start of the fade
        if (isFadeIn)
        {
            EventsManager.Instance?.FadeInSceneTransitionStart();
        }
        else
        {
            EventsManager.Instance?.FadeOutSceneTransitionStart();
        }

        float t = 0f;
        // Block raycasts to prevent interaction during fade
        canvasGroup.blocksRaycasts = true;
        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            float normalizedTime = t / fadeDuration;
            float curveValue = _fadeCurve.Evaluate(normalizedTime);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, curveValue);
            yield return null;
        }
        canvasGroup.alpha = targetAlpha;

        // Unblock raycasts after fade is complete
        if (targetAlpha == 0f)
            canvasGroup.blocksRaycasts = false;

        // Trigger event at the end of the fade
        if (isFadeIn)
        {
            EventsManager.Instance?.FadeInSceneTransitionFinish();
        }
        else
        {
            EventsManager.Instance?.FadeOutSceneTransitionFinish();
        }
    }

    public IEnumerator FadeOut(bool shouldUseSpecialFadeDuration = false, float fadeDurationOverride = -1f)
    {
        float fadeDuration = (fadeDurationOverride > 0f)
            ? fadeDurationOverride
            : (shouldUseSpecialFadeDuration ? _specialFadeDuration : _fadeOutDuration);

        return FadeRoutine(0f, 1f, fadeDuration, isFadeIn: false);
    }

    public IEnumerator FadeIn(bool shouldUseSpecialFadeDuration = false, float fadeDurationOverride = -1f)
    {
        float fadeDuration = (fadeDurationOverride > 0f)
            ? fadeDurationOverride
            : (shouldUseSpecialFadeDuration ? _specialFadeDuration : _fadeInDuration);

        return FadeRoutine(1f, 0f, fadeDuration, isFadeIn: true);
    }
}


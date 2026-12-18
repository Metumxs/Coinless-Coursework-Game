using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    public static FPSCounter Instance { get; private set; }

    [SerializeField] private TextMeshProUGUI _fpsText;
    [SerializeField] private float _updateInterval = 0.5f;
    
    private float _accumulatedTime = 0f;
    private int _framesAccumulated = 0;
    private float _timeLeft;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        _timeLeft = _updateInterval;
        
        if (_fpsText == null)
        {
            Debug.LogWarning("FPS Text компонент не назначен!");
            enabled = false;
        }
    }

    private void Update()
    {
        _timeLeft -= Time.deltaTime;
        _accumulatedTime += Time.timeScale / Time.deltaTime;
        _framesAccumulated++;

        if (_timeLeft <= 0.0f)
        {
            float fps = _accumulatedTime / _framesAccumulated;
            string format = string.Format("FPS: {0:0}", fps);
            
            _fpsText.text = format;

            if (fps < 30)
                _fpsText.color = Color.red;
            else if (fps < 60)
                _fpsText.color = Color.yellow;
            else
                _fpsText.color = Color.green;

            _timeLeft = _updateInterval;
            _accumulatedTime = 0f;
            _framesAccumulated = 0;
        }
    }
}
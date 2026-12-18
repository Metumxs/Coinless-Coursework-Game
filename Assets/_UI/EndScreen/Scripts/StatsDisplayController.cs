using UnityEngine;
using TMPro;
using System;
using Newtonsoft.Json;

/// <summary>
/// Handles the display of stats on the EndScreen.
/// </summary>
public class StatsDisplayController : MonoBehaviour
{
    [Header("Header References")]
    [SerializeField] private TextMeshProUGUI _dateValueText;
    [SerializeField] private TextMeshProUGUI _ratingValueText;

    [Header("Deaths References")]
    [SerializeField] private TextMeshProUGUI _totalDeathsValueText;
    [SerializeField] private Transform    _deathsPerLevelContainer;
    [SerializeField] private GameObject   _deathsPerLevelRowPrefab;

    [Header("Coins References")]
    [SerializeField] private TextMeshProUGUI _totalCoinsValueText;

    [Header("Time Reference")]
    [SerializeField] private TextMeshProUGUI _completionTimeValueText;

    [Header("Rating Settings")]
    [SerializeField, Range(0f,1f)] private float _coinsWeight  = 0.5f;
    [SerializeField, Range(0f,1f)] private float _deathsWeight = 0.5f;

    [Header("Advanced Rating Settings")]
    [SerializeField, Tooltip("Max deaths for normalization (>= this gives 0%)")]
    private int   _maxPossibleDeaths   = 66;
    [SerializeField, Tooltip("Non-linearity for deathRatio (>1 — penalizes more for deaths)")]
    private float _deathSmoothingPower = 4.25f;
    [SerializeField, Tooltip("Non-linearity for coinRatio (>1 — emphasizes coins)")]
    private float _coinSmoothingPower  = 2f;

    private int _maxCoinsToCollect = -1;
    private float _finalRating = -1f;

    private void OnEnable()
    {
        // 1) Date
        _dateValueText.text = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        // 2) Collect data
        int totalDeaths = StatsManager.TotalDeaths;
        int totalCoins  = CoinsManager.TotalCoinsBalance;
        _maxCoinsToCollect = CoinsManager.MaxCoinsToCollect;

        // 3) Rating
        _finalRating = CalculateRating(totalDeaths, totalCoins);
        _ratingValueText.text = $"{_finalRating:F1}%";

        // 4) Time
        float duration = StatsManager.Instance.GetSessionDuration();
        _completionTimeValueText.text = FormatTimeMinutesSecondsMilliseconds(duration);

        // 5) Deaths
        _totalDeathsValueText.text = totalDeaths.ToString();

        // clear previous rows
        for (int i = _deathsPerLevelContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(_deathsPerLevelContainer.GetChild(i).gameObject);
        }

        foreach (var deathsPerLevelDict in StatsManager.DeathsPerLevel)
        {
            var row = Instantiate(_deathsPerLevelRowPrefab, _deathsPerLevelContainer, false);
            var label = row.transform.Find("DeathsRowLabel")?.GetComponent<TextMeshProUGUI>();
            var value = row.transform.Find("DeathsRowValue")?.GetComponent<TextMeshProUGUI>();
            if (label != null) label.text = $"- Deaths on level {deathsPerLevelDict.Key}:";
            if (value != null) value.text = deathsPerLevelDict.Value.ToString();
        }

        // 6) Coins
        _totalCoinsValueText.text = $"{totalCoins} / {_maxCoinsToCollect}";
        
        SaveRunRecord();
    }

    /// <summary>
    /// Calculates the final rating based on the formula:
    /// rating = (deathRatio * deathsWeight + coinRatio * coinsWeight) * 100,
    /// where deathRatio and coinRatio are normalized values.
    /// </summary>
    /// <param name="deaths">Total deaths in the run.</param>
    /// <param name="coins">Total coins collected in the run.</param>
    /// <returns>The final rating.</returns>
    private float CalculateRating(int deaths, int coins)
    {
        // death ratio normalization
        float rawDeathRatio = 1f - (float)deaths / _maxPossibleDeaths;
        float deathRatio = Mathf.Clamp01(rawDeathRatio);
        
        // apply non-linear smoothing
        deathRatio = Mathf.Pow(deathRatio, _deathSmoothingPower);

        // coin ratio normalization
        float coinRatio = Mathf.Clamp01((float)coins / _maxCoinsToCollect);
        coinRatio = Mathf.Pow(coinRatio, _coinSmoothingPower);

        // combine with weights
        float combinedRawRating = deathRatio * _deathsWeight + coinRatio * _coinsWeight;
        combinedRawRating = Mathf.Clamp01(combinedRawRating);

        float rating = combinedRawRating * 100f;
        return Mathf.Round(rating * 10f) / 10f;
    }

    /// <summary>
    /// Formats the given duration in seconds to a string in the format "Xm Ys Zms".
    /// </summary>
    /// <param name="totalSeconds">The duration in seconds.</param>
    /// <returns>The formatted string.</returns>
    private string FormatTimeMinutesSecondsMilliseconds(float totalSeconds)
    {
        int minutes = (int)(totalSeconds / 60f);
        totalSeconds -= minutes * 60f;
        int seconds = (int)totalSeconds;
        int ms      = (int)((totalSeconds - seconds) * 1000f);
        return $"{minutes}m {seconds}s {ms}ms";
    }
    
    private void SaveRunRecord()
    {
        var runRecord = new RunRecord {
            Timestamp        = DateTime.Now,
            SessionDuration  = StatsManager.Instance.GetSessionDuration(),
            Rating           = _finalRating,
            TotalDeaths      = StatsManager.TotalDeaths,
            TotalCoins       = CoinsManager.TotalCoinsBalance,
            LevelDeathsJson  = JsonConvert.SerializeObject(StatsManager.DeathsPerLevel)
        };
        GameManager.RunRecordRepo.Insert(runRecord);
    }
}

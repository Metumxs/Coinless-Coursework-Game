using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Controls the display of score records in the UI, using database.
/// </summary>
public class ScoresRecordsDisplayController : MonoBehaviour
{
    [Header("Prefabs & Containers")]
    [SerializeField] private GameObject _rowPrefab; // Prefab for a single row of score
    [SerializeField] private Transform _scoresRecordsContentContainer; // Container to hold score rows

    [Header("UI Controls")]
    [SerializeField] private TMP_Dropdown _sortDropdown; // Dropdown for selecting sort column
    [SerializeField] private Toggle _isDescendingToggle; // Toggle for sort direction

    private string _currentSortColumn = nameof(RunRecord.Timestamp);
    private bool _isDescending = true;

    private CancellationTokenSource _cancellationTokenSource;
    private Coroutine _loadCoroutine;

    /// <summary>
    /// Called when the object becomes enabled and active.
    /// </summary>
    private void OnEnable()
    {
        RefreshListAsync();
    }

    /// <summary>
    /// Called when the behaviour becomes disabled or inactive.
    /// </summary>
    private void OnDisable()
    {
        CancelCurrentLoad();
    }

    /// <summary>
    /// Called when the sort option changes.
    /// </summary>
    public void OnSortOptionChanged()
    {
        // Update the sort column based on dropdown value
        int idx = _sortDropdown.value;
        _currentSortColumn = idx switch
        {
            0 => nameof(RunRecord.Timestamp),
            1 => nameof(RunRecord.Rating),
            2 => nameof(RunRecord.SessionDuration),
            _ => nameof(RunRecord.Timestamp)
        };
        RefreshListAsync();
    }

    /// <summary>
    /// Called when the sort direction changes.
    /// </summary>
    public void OnSortDirectionChanged()
    {
        // Update the sort direction based on toggle
        _isDescending = _isDescendingToggle.isOn;
        RefreshListAsync();
    }

    /// <summary>
    /// Cancels the current coroutine/task and starts a new load cycle.
    /// </summary>
    private void RefreshListAsync()
    {
        CancelCurrentLoad();
        _cancellationTokenSource = new CancellationTokenSource();
        _loadCoroutine = StartCoroutine(LoadAndDisplayRecordsAsyncRoutine(_cancellationTokenSource.Token));
    }

    /// <summary>
    /// Cancels the active coroutine and token.
    /// </summary>
    private void CancelCurrentLoad()
    {
        if (_cancellationTokenSource != null)
        {
            _cancellationTokenSource.Cancel();
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = null;
        }

        if (_loadCoroutine != null)
        {
            StopCoroutine(_loadCoroutine);
            _loadCoroutine = null;
        }
    }

    /// <summary>
    /// Coroutine: first clears the container, then reads data in Task.Run,
    /// then creates UI rows frame by frame.
    /// </summary>
    private IEnumerator LoadAndDisplayRecordsAsyncRoutine(CancellationToken cancellationToken)
    {
        // 1) Clear old rows
        for (int i = _scoresRecordsContentContainer.childCount - 1; i >= 0; i--)
            Destroy(_scoresRecordsContentContainer.GetChild(i).gameObject);

        // 2) Background loading
        List<RunRecord> records = null;
        var loadTask = Task.Run(() =>
        {
            if (cancellationToken.IsCancellationRequested)
                return;
            records = GameManager.RunRecordRepo.GetAll(_currentSortColumn, _isDescending);
        }, cancellationToken);

        // 3) Wait for Task completion, checking token
        while (!loadTask.IsCompleted)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;
            yield return null;
        }

        if (loadTask.IsFaulted)
        {
            Debug.LogError($"Error loading records: {loadTask.Exception}");
            yield break;
        }

        if (cancellationToken.IsCancellationRequested)
            yield break;

        // 4) Instantiate UI rows one per frame
        for (int i = 0; i < records.Count; i++)
        {
            if (cancellationToken.IsCancellationRequested)
                yield break;
            CreateRow(i + 1, records[i]);
            yield return null;
        }
    }

    /// <summary>
    /// Creates a UI row for a given record.
    /// </summary>
    /// <param name="orderNumber">Order number for display.</param>
    /// <param name="runRecord">The record data to display.</param>
    private void CreateRow(int orderNumber, RunRecord runRecord)
    {
        var go = Instantiate(_rowPrefab, _scoresRecordsContentContainer, worldPositionStays: false);

        SetText(go, "OrderNumberContainer/OrderNumberValue_Container/OrderNumberValue", orderNumber.ToString());
        SetText(go, "DateContainer/DateValue_Container/DateValue", runRecord.Timestamp.ToString("dd/MM/yyyy HH:mm:ss"));
        SetText(go, "TotalRatingContainer/TotalRatingValue_Container/TotalRatingValue", $"{runRecord.Rating:F1}%");
        SetText(go, "TotalCoinsContainer/TotalCoinsValue_Container/TotalCoinsValue", runRecord.TotalCoins.ToString());
        SetText(go, "TotalDeathsContainer/TotalDeathsValue_Container/TotalDeathsValue", runRecord.TotalDeaths.ToString());
        SetText(go, "PlaytimeContainer/PlaytimeValue_Container/PlaytimeValue", FormatTimeWithMilliseconds(runRecord));
    }

    /// <summary>
    /// Sets the text of a UI element given a path.
    /// </summary>
    /// <param name="parent">The parent GameObject containing the UI element.</param>
    /// <param name="relativePath">Path to the UI element.</param>
    /// <param name="text">Text to set.</param>
    private void SetText(GameObject parent, string relativePath, string text)
    {
        var txt = parent.transform.Find(relativePath)?.GetComponent<TextMeshProUGUI>();
        if (txt != null)
            txt.SetText(text);
    }

    /// <summary>
    /// Formats the session duration into a string with minutes, seconds, and milliseconds.
    /// </summary>
    /// <param name="runRecord">The record containing the session duration.</param>
    /// <returns>A formatted time string.</returns>
    private string FormatTimeWithMilliseconds(RunRecord runRecord)
    {
        var ts = TimeSpan.FromSeconds(runRecord.SessionDuration);
        return $"{(int)ts.TotalMinutes}m {ts.Seconds}s {ts.Milliseconds}ms";
    }
}


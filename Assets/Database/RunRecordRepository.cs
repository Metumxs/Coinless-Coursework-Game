using System;
using System.Collections.Generic;
using System.IO;
using SQLite;
using UnityEngine;
using Newtonsoft.Json;

/// <summary>
/// Repository for completed run records.
/// </summary>
public class RunRecordRepository : IRunRecordRepository
{
    private SQLiteConnection _db;
    private bool _isDbInitialized;

    /// <summary>
    /// Ensures database initialization.
    /// </summary>
    private void EnsureInitialization()
    {
        if (_isDbInitialized) return;

        // Get the path to the database file.
        string path = Path.Combine(Application.persistentDataPath, "completed_runs.db");

        // Create a new SQLite connection.
        _db = new SQLiteConnection(path);

        // Create the table if it does not exist.
        _db.CreateTable<RunRecord>();

        // Set the flag to indicate that the database has been initialized.
        _isDbInitialized = true;
    }

    /// <inheritdoc />
    public void Initialize()
    {
        EnsureInitialization();
    }

    /// <inheritdoc />
    public void Insert(RunRecord runRecord)
    {
        EnsureInitialization();

        // If the level deaths JSON is empty, set it to an empty dictionary.
        if (string.IsNullOrEmpty(runRecord.LevelDeathsJson))
            runRecord.LevelDeathsJson = "{}";

        // Insert the run record into the database.
        _db.Insert(runRecord);
    }


    /// <inheritdoc />
    public List<RunRecord> GetAll(string orderByField, bool isDescendingOrderBy = true)
    {
        EnsureInitialization();

        // Get the allowed fields for ordering.
        var orderByAllowedFields = new HashSet<string>
        {
            nameof(RunRecord.Timestamp),
            nameof(RunRecord.Rating),
            nameof(RunRecord.SessionDuration)
        };

        // If the orderByField is not in the allowed fields, set it to the default field.
        if (!orderByAllowedFields.Contains(orderByField))
            orderByField = nameof(RunRecord.Timestamp);

        // Get the order direction string.
        string orderByDirection = isDescendingOrderBy ? "DESC" : "ASC";

        // Build the SQL request.
        string sqlRequest = $"SELECT * FROM RunRecord ORDER BY \"{orderByField}\" {orderByDirection}";

        // Execute the SQL request and return the result.
        return _db.Query<RunRecord>(sqlRequest);
    }


    /// <summary>
    /// Parses the level deaths JSON to a dictionary.
    /// </summary>
    /// <param name="runRecord">The run record to parse.</param>
    /// <returns>The parsed dictionary.</returns>
    public Dictionary<int,int> ParseLevelDeaths(RunRecord runRecord)
    {
        try
        {
            // Try to parse the level deaths JSON to a dictionary.
            return JsonConvert.DeserializeObject<Dictionary<int,int>>(runRecord.LevelDeathsJson);
        }
        catch
        {
            // If the parsing fails, return an empty dictionary.
            return new Dictionary<int,int>();
        }
    }
}


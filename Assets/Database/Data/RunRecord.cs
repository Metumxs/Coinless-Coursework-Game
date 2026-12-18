using System;
using SQLite;

/// <summary>
/// Represents a record of a completed run.
/// </summary>
[Table("RunRecord")]
public class RunRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public DateTime Timestamp { get; set; } // Date of the run completion
    
    public float SessionDuration { get; set; } // Run duration in seconds
    
    public float Rating { get; set; } // Player final run rating
    
    public int TotalDeaths { get; set; } // Total deaths during the run
    
    public int TotalCoins { get; set; } // Total coins collected during the run

    public string LevelDeathsJson { get; set; } // JSON string representation of LevelDeaths dictionary
}

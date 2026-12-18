using System.Collections.Generic;

/// <summary>
/// Interface for working with runs records in the database.
/// </summary>
public interface IRunRecordRepository
{
    void Initialize();

    void Insert(RunRecord runRecord);

    List<RunRecord> GetAll(string orderByField, bool isDescendingOrderBy = true);
}


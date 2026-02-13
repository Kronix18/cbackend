namespace CsBackend.Api.Models;

public class IngestionState : BaseEntity
{
    public required string Source { get; set; }
    public required string Symbol { get; set; }
    public DateTime LastIngestionDate { get; set; }
    public int RecordCount { get; set; }
    public DateTime? LastErrorDate { get; set; }
    public string? LastError { get; set; }
    public bool IsActive { get; set; } = true;
}
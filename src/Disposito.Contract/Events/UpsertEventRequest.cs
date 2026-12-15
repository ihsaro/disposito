namespace Disposito.Contract.Events;

public class UpsertEventRequest
{
    public string? Description { get; set; }
    public DateOnly? EndDate { get; set; }
    public required bool IsPublished { set; get; }
    public required string Name { get; set; }
    public int? PerPersonItemLimit { get; set; }
    public required DateOnly StartDate { get; set; }
}

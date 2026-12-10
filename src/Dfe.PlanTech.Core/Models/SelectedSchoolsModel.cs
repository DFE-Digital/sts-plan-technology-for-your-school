namespace Dfe.PlanTech.Core.Models;

public class SelectedEstablishmentsModel
{
    public int? FocusedEstablishmentId { get; set; }

    public IEnumerable<int> SelectedEstablishmentIds { get; set; } = [];

    public int Count()
    {
        return FocusedEstablishmentId.HasValue ? 1 : SelectedEstablishmentIds.Count();
    }

    public IEnumerable<int> GetEstablishmentIds()
    {
        return FocusedEstablishmentId.HasValue
            ? [FocusedEstablishmentId.Value]
            : SelectedEstablishmentIds;
    }
}

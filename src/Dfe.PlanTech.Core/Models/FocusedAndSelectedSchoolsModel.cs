using System.Text.Json;

namespace Dfe.PlanTech.Core.Models;

public class FocusedAndSelectedSchoolsModel
{
    public string? SessionSchoolsJson { get; set; }

    public SelectedEstablishmentsModel? SessionSchools =>
        string.IsNullOrWhiteSpace(SessionSchoolsJson)
            ? null
            : JsonSerializer.Deserialize<SelectedEstablishmentsModel>(SessionSchoolsJson);
}

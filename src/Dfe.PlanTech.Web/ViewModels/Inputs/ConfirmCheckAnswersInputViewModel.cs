using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using Dfe.PlanTech.Core.Models;

namespace Dfe.PlanTech.Web.ViewModels.Inputs;

[ExcludeFromCodeCoverage]
public class ConfirmCheckAnswersInputViewModel : FocusedAndSelectedSchoolsModel
{
    [Required]
    public string SubmissionId { get; init; } = null!;
}

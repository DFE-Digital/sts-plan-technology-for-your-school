using Dfe.PlanTech.Core.DataTransferObjects.Sql;
using Dfe.PlanTech.Core.Models;

namespace Dfe.PlanTech.Application.Workflows.Interfaces;

public interface IEstablishmentWorkflow
{
    Task<SqlEstablishmentDto> GetOrCreateSchoolAsync(
        string establishmentUrn,
        string establishmentName
    );
    Task<SqlEstablishmentDto> GetOrCreateEstablishmentAsync(EstablishmentModel establishmentModel);
    Task<List<SqlEstablishmentDto>> GetOrCreateEstablishmentsAsync(
        IEnumerable<EstablishmentModel> establishmentModels
    );
    Task<SqlEstablishmentDto?> GetEstablishmentByIdAsync(int id);
    Task<IEnumerable<SqlEstablishmentDto>> GetEstablishmentsByIdsAsync(
        IEnumerable<int> establishmentIds
    );
    Task<SqlEstablishmentDto?> GetEstablishmentByReferenceAsync(string establishmentReference);
    Task<IEnumerable<SqlEstablishmentDto>> GetEstablishmentsByReferencesAsync(
        IEnumerable<string> establishmentReferences
    );
    Task<int> RecordGroupSelectionAsync(UserGroupSelectionModel userGroupSelectionModel);
}

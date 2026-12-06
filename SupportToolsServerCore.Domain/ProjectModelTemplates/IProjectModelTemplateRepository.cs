using System.Threading;
using System.Threading.Tasks;
using SupportToolsServerCore.Domain.Sync;

namespace SupportToolsServerCore.Domain.ProjectModelTemplates;

public interface IProjectModelTemplateRepository : ICrudRepository<ProjectModelTemplate, ProjectModelTemplateId>
{
    //სახელი რეგისტრის გარეშე ედრება (OrdinalIgnoreCase), ბაზის collation-ისგან დამოუკიდებლად
    Task<ProjectModelTemplate?> GetByName(string name, CancellationToken cancellationToken);
}

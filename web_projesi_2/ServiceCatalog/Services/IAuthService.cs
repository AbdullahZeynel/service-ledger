using ServiceCatalog.Models.Entities;

namespace ServiceCatalog.Services;

public interface IAuthService
{
    Task<SysAdmin?> ValidateAsync(string username, string password);
}

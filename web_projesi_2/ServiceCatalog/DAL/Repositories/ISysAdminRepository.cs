using ServiceCatalog.Models.Entities;

namespace ServiceCatalog.DAL.Repositories;

public interface ISysAdminRepository
{
    Task<SysAdmin?> GetByUsernameAsync(string username);
    Task<bool> AnyAsync();
    Task AddAsync(SysAdmin admin);
}

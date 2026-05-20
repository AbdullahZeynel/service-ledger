using ServiceCatalog.Models.Entities;

namespace ServiceCatalog.DAL.Repositories;

public interface IServisRepository
{
    Task<List<KonteynerServis>> GetAllAsync();
    Task<List<KonteynerServis>> SearchByNameAsync(string query);
    Task<List<KonteynerServis>> SearchByPortAsync(int port);
    Task<KonteynerServis?> GetByIdAsync(int id);
    Task AddAsync(KonteynerServis servis);
    Task UpdateAsync(KonteynerServis servis);
    Task DeleteAsync(KonteynerServis servis);
}

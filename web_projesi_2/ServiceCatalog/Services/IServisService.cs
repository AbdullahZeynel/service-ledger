using ServiceCatalog.Models.ViewModels;

namespace ServiceCatalog.Services;

public interface IServisService
{
    Task<List<ServisListItemViewModel>> GetAllAsync();
    Task<List<ServisListItemViewModel>> SearchAsync(string q);
    Task<ServisDetailViewModel?> GetDetailAsync(int id);
    Task<ServisEditViewModel?> GetEditAsync(int id);
    Task CreateAsync(ServisCreateViewModel model);
    Task<bool> UpdateAsync(ServisEditViewModel model);
    Task<(bool success, string? servisAdi)> DeleteAsync(int id);
    Task<ServisDetailViewModel?> GetDeleteConfirmAsync(int id);
}

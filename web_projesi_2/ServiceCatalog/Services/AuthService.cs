using ServiceCatalog.DAL.Repositories;
using ServiceCatalog.Models.Entities;

namespace ServiceCatalog.Services;

public class AuthService : IAuthService
{
    private readonly ISysAdminRepository _adminRepository;

    public AuthService(ISysAdminRepository adminRepository)
    {
        _adminRepository = adminRepository;
    }

    public async Task<SysAdmin?> ValidateAsync(string username, string password)
    {
        var admin = await _adminRepository.GetByUsernameAsync(username);
        if (admin == null) return null;

        return BCrypt.Net.BCrypt.Verify(password, admin.PasswordHash) ? admin : null;
    }
}

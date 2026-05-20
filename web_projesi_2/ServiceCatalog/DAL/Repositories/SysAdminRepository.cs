using Microsoft.EntityFrameworkCore;
using ServiceCatalog.Models.Entities;

namespace ServiceCatalog.DAL.Repositories;

public class SysAdminRepository : ISysAdminRepository
{
    private readonly AppDbContext _context;

    public SysAdminRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<SysAdmin?> GetByUsernameAsync(string username)
        => await _context.SysAdmins.FirstOrDefaultAsync(s => s.Username == username);

    public async Task<bool> AnyAsync()
        => await _context.SysAdmins.AnyAsync();

    public async Task AddAsync(SysAdmin admin)
    {
        await _context.SysAdmins.AddAsync(admin);
        await _context.SaveChangesAsync();
    }
}

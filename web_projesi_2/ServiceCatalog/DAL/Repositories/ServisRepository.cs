using Microsoft.EntityFrameworkCore;
using ServiceCatalog.Models.Entities;

namespace ServiceCatalog.DAL.Repositories;

public class ServisRepository : IServisRepository
{
    private readonly AppDbContext _context;

    public ServisRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<KonteynerServis>> GetAllAsync()
        => await _context.KonteynerServisler.OrderByDescending(s => s.OlusturulmaTarihi).ToListAsync();

    public async Task<List<KonteynerServis>> SearchByNameAsync(string query)
        => await _context.KonteynerServisler
            .Where(s => s.ServisAdi.ToLower().Contains(query.ToLower()))
            .OrderByDescending(s => s.OlusturulmaTarihi)
            .ToListAsync();

    public async Task<List<KonteynerServis>> SearchByPortAsync(int port)
        => await _context.KonteynerServisler
            .Where(s => s.PortNumarasi == port)
            .OrderByDescending(s => s.OlusturulmaTarihi)
            .ToListAsync();

    public async Task<KonteynerServis?> GetByIdAsync(int id)
        => await _context.KonteynerServisler.FirstOrDefaultAsync(s => s.Id == id);

    public async Task AddAsync(KonteynerServis servis)
    {
        await _context.KonteynerServisler.AddAsync(servis);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(KonteynerServis servis)
    {
        _context.KonteynerServisler.Update(servis);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(KonteynerServis servis)
    {
        _context.KonteynerServisler.Remove(servis);
        await _context.SaveChangesAsync();
    }
}

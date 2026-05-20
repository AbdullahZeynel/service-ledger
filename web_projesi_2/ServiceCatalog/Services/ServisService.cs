using ServiceCatalog.DAL.Repositories;
using ServiceCatalog.Models.Entities;
using ServiceCatalog.Models.ViewModels;

namespace ServiceCatalog.Services;

public class ServisService : IServisService
{
    private readonly IServisRepository _repository;
    private static readonly string[] AllowedMimeTypes = ["image/jpeg", "image/png", "image/gif", "image/webp", "image/bmp", "image/svg+xml"];
    private const long MaxFileSizeBytes = 5 * 1024 * 1024;

    public ServisService(IServisRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<ServisListItemViewModel>> GetAllAsync()
    {
        var list = await _repository.GetAllAsync();
        return list.Select(MapToListItem).ToList();
    }

    public async Task<List<ServisListItemViewModel>> SearchAsync(string q)
    {
        if (string.IsNullOrWhiteSpace(q))
            return await GetAllAsync();

        List<KonteynerServis> results;
        if (int.TryParse(q.Trim(), out int port))
            results = await _repository.SearchByPortAsync(port);
        else
            results = await _repository.SearchByNameAsync(q.Trim());

        return results.Select(MapToListItem).ToList();
    }

    public async Task<ServisDetailViewModel?> GetDetailAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return null;
        return MapToDetail(entity);
    }

    public async Task<ServisEditViewModel?> GetEditAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return null;

        return new ServisEditViewModel
        {
            Id = entity.Id,
            ServisAdi = entity.ServisAdi,
            PortNumarasi = entity.PortNumarasi,
            ImajTipi = entity.ImajTipi,
            Aciklama = entity.Aciklama,
            MevcutMimariSemasi = entity.MimariSemasi,
            SanallaştırmaPlatformu = entity.SanallaştırmaPlatformu
        };
    }

    public async Task CreateAsync(ServisCreateViewModel model)
    {
        var entity = new KonteynerServis
        {
            ServisAdi = model.ServisAdi,
            PortNumarasi = model.PortNumarasi,
            ImajTipi = model.ImajTipi,
            Aciklama = model.Aciklama,
            SanallaştırmaPlatformu = model.SanallaştırmaPlatformu,
            OlusturulmaTarihi = DateTime.Now
        };

        if (model.MimariSemasiFile != null)
            entity.MimariSemasi = await ProcessImageAsync(model.MimariSemasiFile);

        await _repository.AddAsync(entity);
    }

    public async Task<bool> UpdateAsync(ServisEditViewModel model)
    {
        var entity = await _repository.GetByIdAsync(model.Id);
        if (entity == null) return false;

        entity.ServisAdi = model.ServisAdi;
        entity.PortNumarasi = model.PortNumarasi;
        entity.ImajTipi = model.ImajTipi;
        entity.Aciklama = model.Aciklama;
        entity.SanallaştırmaPlatformu = model.SanallaştırmaPlatformu;

        if (model.MimariSemasiFile != null)
            entity.MimariSemasi = await ProcessImageAsync(model.MimariSemasiFile);

        await _repository.UpdateAsync(entity);
        return true;
    }

    public async Task<(bool success, string? servisAdi)> DeleteAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity == null) return (false, null);

        var name = entity.ServisAdi;
        await _repository.DeleteAsync(entity);
        return (true, name);
    }

    public async Task<ServisDetailViewModel?> GetDeleteConfirmAsync(int id)
        => await GetDetailAsync(id);

    private static async Task<byte[]> ProcessImageAsync(IFormFile file)
    {
        if (file.Length > MaxFileSizeBytes)
            throw new InvalidOperationException("Dosya boyutu 5MB'ı geçemez.");

        if (!AllowedMimeTypes.Contains(file.ContentType.ToLower()))
            throw new InvalidOperationException("Sadece resim dosyaları yüklenebilir (JPEG, PNG, GIF, WEBP, BMP, SVG).");

        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        return ms.ToArray();
    }

    private static ServisListItemViewModel MapToListItem(KonteynerServis e) => new()
    {
        Id = e.Id,
        ServisAdi = e.ServisAdi,
        PortNumarasi = e.PortNumarasi,
        ImajTipi = e.ImajTipi,
        MimariSemasi = e.MimariSemasi,
        OlusturulmaTarihi = e.OlusturulmaTarihi
    };

    private static ServisDetailViewModel MapToDetail(KonteynerServis e) => new()
    {
        Id = e.Id,
        ServisAdi = e.ServisAdi,
        PortNumarasi = e.PortNumarasi,
        ImajTipi = e.ImajTipi,
        Aciklama = e.Aciklama,
        MimariSemasi = e.MimariSemasi,
        SanallaştırmaPlatformu = e.SanallaştırmaPlatformu,
        OlusturulmaTarihi = e.OlusturulmaTarihi
    };
}

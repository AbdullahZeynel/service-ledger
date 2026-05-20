namespace ServiceCatalog.Models.ViewModels;

public class ServisDetailViewModel
{
    public int Id { get; set; }
    public string ServisAdi { get; set; } = string.Empty;
    public int PortNumarasi { get; set; }
    public string ImajTipi { get; set; } = string.Empty;
    public string? Aciklama { get; set; }
    public byte[]? MimariSemasi { get; set; }
    public string? SanallaştırmaPlatformu { get; set; }
    public DateTime OlusturulmaTarihi { get; set; }
}

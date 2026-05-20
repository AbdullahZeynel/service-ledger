namespace ServiceCatalog.Models.ViewModels;

public class ServisListItemViewModel
{
    public int Id { get; set; }
    public string ServisAdi { get; set; } = string.Empty;
    public int PortNumarasi { get; set; }
    public string ImajTipi { get; set; } = string.Empty;
    public byte[]? MimariSemasi { get; set; }
    public DateTime OlusturulmaTarihi { get; set; }
}

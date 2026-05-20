using System.ComponentModel.DataAnnotations;

namespace ServiceCatalog.Models.Entities;

public class KonteynerServis
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string ServisAdi { get; set; } = string.Empty;

    [Required]
    [Range(1, 65535)]
    public int PortNumarasi { get; set; }

    [Required]
    public string ImajTipi { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Aciklama { get; set; }

    public byte[]? MimariSemasi { get; set; }

    [MaxLength(100)]
    public string? SanallaştırmaPlatformu { get; set; }

    public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
}

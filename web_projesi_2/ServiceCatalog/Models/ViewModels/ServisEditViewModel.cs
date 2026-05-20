using System.ComponentModel.DataAnnotations;

namespace ServiceCatalog.Models.ViewModels;

public class ServisEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Servis adı zorunludur.")]
    [MaxLength(100, ErrorMessage = "Servis adı en fazla 100 karakter olabilir.")]
    [Display(Name = "Servis Adı")]
    public string ServisAdi { get; set; } = string.Empty;

    [Required(ErrorMessage = "Port numarası zorunludur.")]
    [Range(1, 65535, ErrorMessage = "Port numarası 1-65535 arasında olmalıdır.")]
    [Display(Name = "Port Numarası")]
    public int PortNumarasi { get; set; }

    [Required(ErrorMessage = "İmaj tipi zorunludur.")]
    [Display(Name = "İmaj Tipi")]
    public string ImajTipi { get; set; } = string.Empty;

    [MaxLength(1000, ErrorMessage = "Açıklama en fazla 1000 karakter olabilir.")]
    [Display(Name = "Açıklama")]
    public string? Aciklama { get; set; }

    [Display(Name = "Mimari Şeması")]
    public IFormFile? MimariSemasiFile { get; set; }

    public byte[]? MevcutMimariSemasi { get; set; }

    [MaxLength(100, ErrorMessage = "Sanallaştırma platformu en fazla 100 karakter olabilir.")]
    [Display(Name = "Sanallaştırma Platformu")]
    public string? SanallaştırmaPlatformu { get; set; }
}

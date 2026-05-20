using System.ComponentModel.DataAnnotations;

namespace ServiceCatalog.Models.Entities;

public class SysAdmin
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;
}

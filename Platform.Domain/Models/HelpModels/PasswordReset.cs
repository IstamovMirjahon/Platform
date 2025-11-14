using Platform.Domain.Entities;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Platform.Domain.Models.HelpModels;

[Table("PasswordReset", Schema = "Platform")]
public class PasswordReset : BaseEntity
{
    [Required]
    public Guid UserId { get; set; } // Foydalanuvchi ID si
    [Required]
    public string Token { get; set; } = string.Empty;// Parolni tiklash tokeni
    [Required]
    public DateTime ExpiryDate { get; set; } // Amal qilish muddati
}


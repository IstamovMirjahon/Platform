using System.ComponentModel.DataAnnotations.Schema;

namespace Platform.Domain.Entities;

[Table("Base", Schema = "Platform")]
public class Base
{
    public Guid Id { get; set; }
}


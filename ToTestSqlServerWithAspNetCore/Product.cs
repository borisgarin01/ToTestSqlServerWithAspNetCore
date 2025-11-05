using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace ToTestSqlServerWithAspNetCore;

public sealed record Product(
    [property: Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [property:JsonPropertyName("id")] long Id,
    [Required]
    [property:JsonPropertyName("name")]
    [MaxLength(255)] string Name);

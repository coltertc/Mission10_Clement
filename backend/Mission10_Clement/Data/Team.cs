using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission10_Clement.Data;

/// <summary>Entity for the Teams table in the bowling league database.</summary>
public class Team
{
    [Key]
    [Column("TeamID")] // Matches SQLite column name.
    public int TeamID { get; set; }

    [Required]
    public string TeamName { get; set; } = null!;
}

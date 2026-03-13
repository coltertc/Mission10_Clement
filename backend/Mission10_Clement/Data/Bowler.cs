using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission10_Clement.Data;

/// <summary>Entity for the Bowlers table in the bowling league database.</summary>
public class Bowler
{
    [Key]
    [Column("BowlerID")] // Matches SQLite column name.
    public int BowlerId { get; set; }

    [Required]
    public string BowlerLastName { get; set; } = null!;

    [Required]
    public string BowlerFirstName { get; set; } = null!;

    public string? BowlerMiddleInit { get; set; }

    public string BowlerAddress { get; set; } = null!;

    public string BowlerCity { get; set; } = null!;

    public string BowlerState { get; set; } = null!;

    public string BowlerZip { get; set; } = null!;

    public string BowlerPhoneNumber { get; set; } = null!;

    [ForeignKey("Team")]
    [Column("TeamID")] // Matches SQLite column name.
    public int TeamID { get; set; }

    public Team? Team { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pandithan.Project.Kalapila.Data.Entities;

[Table("FanCompetorMapping")]
public class FanCompetorMapping
{
    [Key]
    public long FanMapid { get; set; }

    public long UserId { get; set; }

    public long CompMapid { get; set; }

    public DateTime VotedDate { get; set; } = DateTime.UtcNow;

    // Navigation
    [ForeignKey(nameof(UserId))]
    public UserDetail? User { get; set; }

    [ForeignKey(nameof(CompMapid))]
    public CompetorTopicMapping? CompetorMapping { get; set; }
}

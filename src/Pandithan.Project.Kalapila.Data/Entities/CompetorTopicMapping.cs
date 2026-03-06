using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pandithan.Project.Kalapila.Data.Entities;

[Table("CompetorTopicMapping")]
public class CompetorTopicMapping
{
    [Key]
    public long CompMapidd { get; set; }

    public long TopicId { get; set; }

    public long CompetorId { get; set; }

    public DateTime CreateTrackDate { get; set; } = DateTime.UtcNow;

    // Navigation
    [ForeignKey(nameof(TopicId))]
    public TopicDetail? Topic { get; set; }

    [ForeignKey(nameof(CompetorId))]
    public CompetorDetail? Competor { get; set; }

    public ICollection<FanCompetorMapping> FanVotes { get; set; } = new List<FanCompetorMapping>();
}

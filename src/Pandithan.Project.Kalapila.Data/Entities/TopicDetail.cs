using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pandithan.Project.Kalapila.Data.Entities;

[Table("TopicDetails")]
public class TopicDetail
{
    [Key]
    public long TopicId { get; set; }

    [Required]
    [MaxLength(300)]
    public string TopicName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public long CreatedUserId { get; set; }

    public DateTime CreatedTrackDate { get; set; } = DateTime.UtcNow;

    // Navigation
    [ForeignKey(nameof(CreatedUserId))]
    public UserDetail? CreatedByUser { get; set; }

    public ICollection<CompetorTopicMapping> CompetorMappings { get; set; } = new List<CompetorTopicMapping>();
    public ICollection<MessageLog> Messages { get; set; } = new List<MessageLog>();
}

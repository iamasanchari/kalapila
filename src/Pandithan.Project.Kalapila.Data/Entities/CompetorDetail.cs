using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pandithan.Project.Kalapila.Data.Entities;

[Table("CompetorDetails")]
public class CompetorDetail
{
    [Key]
    [Column("CompetorID")]
    public long CompetorId { get; set; }

    [Required]
    [MaxLength(300)]
    public string CompetorName { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public long CreatedUserId { get; set; }

    public DateTime CreatedTrackDate { get; set; } = DateTime.UtcNow;

    // Navigation
    [ForeignKey(nameof(CreatedUserId))]
    public UserDetail? CreatedByUser { get; set; }

    public ICollection<CompetorTopicMapping> TopicMappings { get; set; } = new List<CompetorTopicMapping>();
}

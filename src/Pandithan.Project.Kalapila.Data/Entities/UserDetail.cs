using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pandithan.Project.Kalapila.Data.Entities;

[Table("UserDetails")]
public class UserDetail
{
    [Key]
    public long UserId { get; set; }

    [Required]
    [MaxLength(100)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [MaxLength(256)]
    public string Password { get; set; } = string.Empty;

    // Navigation
    public ICollection<MessageLog> Messages { get; set; } = new List<MessageLog>();
    public ICollection<FanCompetorMapping> FanVotes { get; set; } = new List<FanCompetorMapping>();
    public ICollection<TopicDetail> CreatedTopics { get; set; } = new List<TopicDetail>();
    public ICollection<CompetorDetail> CreatedCompetors { get; set; } = new List<CompetorDetail>();
}

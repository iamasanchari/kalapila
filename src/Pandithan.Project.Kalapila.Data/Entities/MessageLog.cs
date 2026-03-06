using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Pandithan.Project.Kalapila.Data.Entities;

[Table("MessageLog")]
public class MessageLog
{
    [Key]
    public long MsgId { get; set; }

    public long SenderId { get; set; }

    public long TopicId { get; set; }

    [MaxLength(2000)]
    public string MessgeContent { get; set; } = string.Empty;

    public DateTime TrackTimeLog { get; set; } = DateTime.UtcNow;

    // Navigation
    [ForeignKey(nameof(SenderId))]
    public UserDetail? Sender { get; set; }

    [ForeignKey(nameof(TopicId))]
    public TopicDetail? Topic { get; set; }
}

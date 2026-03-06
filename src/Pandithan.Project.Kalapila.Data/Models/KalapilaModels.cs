namespace Pandithan.Project.Kalapila.Data.Models;

public class UserModel
{
    public long UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UserValdationModel : UserModel
{
    public bool IsValidLogin { get; set; }
    public string? AlertMessage { get; set; }
}

public class UserViewModel : UserModel { }

public class MessageModel
{
    public long MsgId { get; set; }
    public long SenderId { get; set; }
    public long TopicId { get; set; }
    public string MessgeContent { get; set; } = string.Empty;
}

public class MessageViewModel : MessageModel
{
    public string SenderName { get; set; } = string.Empty;
}

public class TopicModel
{
    public long TopicId { get; set; }
    public string TopicName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public List<CompetorModel> Competors { get; set; } = new();
}

public class CompetorModel
{
    public long CompetorId { get; set; }
    public long TopicCompetorMapId { get; set; }
    public string CompetorName { get; set; } = string.Empty;
    public long NoOfFans { get; set; }
    public bool IsActive { get; set; }
}

public class CompetorVoteModel
{
    public long UserId { get; set; }
    public long CompMapid { get; set; }
}

public class TopicCreationModel
{
    public long TopicId { get; set; }
    public string TopicName { get; set; } = string.Empty;
    public bool IsArgumentCb { get; set; }
    public string? Arg1 { get; set; }
    public string? Arg2 { get; set; }
    public long CreatorId { get; set; }
}

public class PostbackResponseModel
{
    public bool IsSuccess { get; set; }
    public string ResponseMessage { get; set; } = string.Empty;
}

public class DashBoardModel
{
    public List<TopicModel> DiscussionTopics { get; set; } = new();
}

public class DiscussionViewModel
{
    public bool IsValidDiscussion { get; set; }
    public TopicModel DiscussionTopic { get; set; } = new();
    public List<MessageViewModel> DiscussionMessages { get; set; } = new();
}

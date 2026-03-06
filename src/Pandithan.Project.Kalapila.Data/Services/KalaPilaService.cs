using Pandithan.Project.Kalapila.Data.Models;
using Pandithan.Project.Kalapila.Data.Repositories.Interfaces;

namespace Pandithan.Project.Kalapila.Data.Services;

/// <summary>
/// Application service layer — orchestrates repositories.
/// All database operations go through repositories; no EF Core or SQL appears here.
/// </summary>
public class KalaPilaService
{
    private readonly IUserRepository _userRepo;
    private readonly ITopicRepository _topicRepo;
    private readonly ICompetorRepository _competorRepo;
    private readonly IMessageRepository _messageRepo;
    private readonly IVoteRepository _voteRepo;

    public KalaPilaService(
        IUserRepository userRepo,
        ITopicRepository topicRepo,
        ICompetorRepository competorRepo,
        IMessageRepository messageRepo,
        IVoteRepository voteRepo)
    {
        _userRepo = userRepo;
        _topicRepo = topicRepo;
        _competorRepo = competorRepo;
        _messageRepo = messageRepo;
        _voteRepo = voteRepo;
    }

    // ─── User ────────────────────────────────────────────────────────────────

    public async Task<UserValdationModel> GetValidatedUserAsync(UserModel user)
    {
        var result = new UserValdationModel { UserName = user.UserName.Trim() };

        try
        {
            var dbUser = await _userRepo.GetOrCreateUserAsync(user.UserName, user.Password);
            result.IsValidLogin = true;
            result.UserId = dbUser.UserId;
        }
        catch (InvalidOperationException ex) when (ex.Message == "INVALID_PASSWORD")
        {
            result.IsValidLogin = false;
            result.UserId = 0;
            result.AlertMessage = "Invalid password.";
        }

        return result;
    }

    // ─── Discussion ───────────────────────────────────────────────────────────

    public async Task<DiscussionViewModel> GetDiscussionViewAsync(long discussionId)
    {
        var retModel = new DiscussionViewModel();

        var topic = await _topicRepo.GetTopicWithCompetorsAsync(discussionId);
        if (topic is null)
        {
            retModel.IsValidDiscussion = false;
            return retModel;
        }

        retModel.IsValidDiscussion = true;
        retModel.DiscussionTopic = MapTopicModel(topic);
        retModel.DiscussionMessages = await GetAllMessagesAsync(discussionId);

        return retModel;
    }

    // ─── Topics ───────────────────────────────────────────────────────────────

    public async Task<TopicModel?> GetTopicDetailsAsync(long topicId)
    {
        var topic = await _topicRepo.GetTopicWithCompetorsAsync(topicId);
        return topic is null ? null : MapTopicModel(topic);
    }

    public async Task<List<TopicModel>> GetAllTopicsAsync()
    {
        var topics = await _topicRepo.GetAllTopicsWithCompetorsAsync();
        return topics.Select(MapTopicModel).ToList();
    }

    public async Task<PostbackResponseModel> CreateNewTopicAsync(TopicCreationModel topic)
    {
        var topicId = await _topicRepo.CreateTopicAsync(topic.TopicName, topic.CreatorId);

        if (topicId == 0)
            return new PostbackResponseModel { IsSuccess = false, ResponseMessage = "Sorry! Similar Topic Already Created" };

        if (!topic.IsArgumentCb)
            return new PostbackResponseModel { IsSuccess = true, ResponseMessage = "Success" };

        if (string.IsNullOrWhiteSpace(topic.Arg1) || string.IsNullOrWhiteSpace(topic.Arg2))
            return new PostbackResponseModel { IsSuccess = false, ResponseMessage = "Both competitor names are required." };

        var competor1 = await _competorRepo.GetOrCreateCompetorAsync(topic.Arg1, topic.CreatorId);
        var competor2 = await _competorRepo.GetOrCreateCompetorAsync(topic.Arg2, topic.CreatorId);

        await _competorRepo.MapCompetorToTopicAsync(topicId, competor1);
        await _competorRepo.MapCompetorToTopicAsync(topicId, competor2);

        return new PostbackResponseModel { IsSuccess = true, ResponseMessage = "Success" };
    }

    // ─── Messages ─────────────────────────────────────────────────────────────

    public async Task<bool> PushMessageAsync(MessageModel msg) =>
        await _messageRepo.PushMessageAsync(msg.SenderId, msg.TopicId, msg.MessgeContent);

    public async Task<List<MessageViewModel>> GetAllMessagesAsync(long topicId)
    {
        var messages = await _messageRepo.GetMessagesByTopicAsync(topicId);
        return messages.Select(m => new MessageViewModel
        {
            MsgId = m.MsgId,
            SenderId = m.SenderId,
            TopicId = m.TopicId,
            MessgeContent = m.MessgeContent,
            SenderName = m.Sender?.UserName ?? string.Empty
        }).ToList();
    }

    // ─── Votes ────────────────────────────────────────────────────────────────

    public async Task<bool> PushVoteAsync(CompetorVoteModel vote) =>
        await _voteRepo.PushVoteAsync(vote.UserId, vote.CompMapid);

    // ─── Mapping helpers ──────────────────────────────────────────────────────

    private static TopicModel MapTopicModel(Entities.TopicDetail topic) => new()
    {
        TopicId = topic.TopicId,
        TopicName = topic.TopicName,
        IsActive = topic.IsActive,
        Competors = topic.CompetorMappings.Select(m => new CompetorModel
        {
            CompetorId = m.CompetorId,
            TopicCompetorMapId = m.CompMapidd,
            CompetorName = m.Competor?.CompetorName ?? string.Empty,
            IsActive = m.Competor?.IsActive ?? false,
            NoOfFans = m.FanVotes.Count
        }).ToList()
    };
}

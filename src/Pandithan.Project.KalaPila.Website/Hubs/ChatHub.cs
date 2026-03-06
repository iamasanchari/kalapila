using Microsoft.AspNetCore.SignalR;
using Pandithan.Project.Kalapila.Data.Models;
using Pandithan.Project.Kalapila.Data.Services;

namespace Pandithan.Project.KalaPila.Website.Hubs;

public class ChatHub : Hub
{
    private readonly KalaPilaService _service;

    public ChatHub(KalaPilaService service)
    {
        _service = service;
    }

    public async Task SendMessage(string user, string message, string topicId, string uid)
    {
        var msg = new MessageModel
        {
            SenderId = Convert.ToInt64(uid),
            MessgeContent = message,
            TopicId = Convert.ToInt64(topicId)
        };

        await _service.PushMessageAsync(msg);

        await Clients.All.SendAsync("ReceiveMessage", user, message, topicId, uid);
    }

    public async Task JoinTopic(string topicId) =>
        await Groups.AddToGroupAsync(Context.ConnectionId, topicId);

    public async Task LeaveTopic(string topicId) =>
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, topicId);
}

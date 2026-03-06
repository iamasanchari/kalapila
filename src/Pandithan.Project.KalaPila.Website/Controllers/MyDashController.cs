using Microsoft.AspNetCore.Mvc;
using Pandithan.Project.Kalapila.Data.Models;
using Pandithan.Project.Kalapila.Data.Services;

namespace Pandithan.Project.KalaPila.Website.Controllers;

public class MyDashController : Controller
{
    private readonly KalaPilaService _service;

    public MyDashController(KalaPilaService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        if (string.IsNullOrWhiteSpace(Request.Cookies["Uid"]))
            return RedirectToAction("Index", "Home");

        var model = new DashBoardModel
        {
            DiscussionTopics = await _service.GetAllTopicsAsync()
        };

        return View("Index", model);
    }

    [HttpPost]
    public async Task<PostbackResponseModel> CreatePost(TopicCreationModel topic)
    {
        // Inject CreatorId from cookie
        if (long.TryParse(Request.Cookies["Uid"], out var userId))
            topic.CreatorId = userId;

        return await _service.CreateNewTopicAsync(topic);
    }
}

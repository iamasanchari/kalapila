using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pandithan.Project.Kalapila.Data.Models;
using Pandithan.Project.Kalapila.Data.Services;
using Pandithan.Project.KalaPila.Website.Models;

namespace Pandithan.Project.KalaPila.Website.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly KalaPilaService _service;

    public HomeController(ILogger<HomeController> logger, KalaPilaService service)
    {
        _logger = logger;
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        // Clear all cookies on landing (logout)
        foreach (var key in Request.Cookies.Keys)
            Response.Cookies.Delete(key);

        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Index(UserModel user)
    {
        var validatedUser = await _service.GetValidatedUserAsync(user);

        if (validatedUser.IsValidLogin)
        {
            var cookieOptions = new CookieOptions { Expires = DateTime.Now.AddMinutes(60) };
            Response.Cookies.Append("NickName", validatedUser.UserName, cookieOptions);
            Response.Cookies.Append("Uid", validatedUser.UserId.ToString(), cookieOptions);
            return RedirectToAction("Index", "MyDash");
        }

        ViewBag.Invalidlogin = "Yes";
        return View(user);
    }

    public async Task<IActionResult> KalapilaGround()
    {
        if (!IsLoggedIn()) return RedirectToAction("Index", "Home");

        var cookieOptions = new CookieOptions { Expires = DateTime.Now.AddMinutes(60) };
        Response.Cookies.Append("CurrTopic", "1", cookieOptions);

        return View(await _service.GetDiscussionViewAsync(1));
    }

    [Route("Home/KalapilaGround/{topicId:long}")]
    public async Task<IActionResult> KalapilaGround(long topicId)
    {
        if (!IsLoggedIn()) return RedirectToAction("Index", "Home");

        var cookieOptions = new CookieOptions { Expires = DateTime.Now.AddMinutes(60) };
        Response.Cookies.Append("CurrTopic", topicId.ToString(), cookieOptions);

        return View("KalapilaGround", await _service.GetDiscussionViewAsync(topicId));
    }

    [HttpPost]
    [Route("Home/KalapilaGround/RechargeCompetor")]
    public async Task<PostbackResponseModel> RechargeCompetor(string competorMapid)
    {
        var userId = GetUserIdFromCookie();

        var voteModel = new CompetorVoteModel
        {
            UserId = userId,
            CompMapid = Convert.ToInt64(competorMapid)
        };

        var success = await _service.PushVoteAsync(voteModel);

        return success
            ? new PostbackResponseModel { IsSuccess = true, ResponseMessage = "Your Vote Marked Successfully" }
            : new PostbackResponseModel { IsSuccess = false, ResponseMessage = "Sorry!! You Already Voted" };
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });

    private bool IsLoggedIn() =>
        !string.IsNullOrWhiteSpace(Request.Cookies["Uid"]);

    private long GetUserIdFromCookie() =>
        long.TryParse(Request.Cookies["Uid"], out var id) ? id : 0;
}

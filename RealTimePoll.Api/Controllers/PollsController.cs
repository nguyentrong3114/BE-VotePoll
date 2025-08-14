using Microsoft.AspNetCore.Mvc;
using RealTimePoll.Application.Services;

namespace RealTimePoll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PollsController : ControllerBase
{
    private readonly PollService _pollService;

    public PollsController(PollService pollService)
    {
        _pollService = pollService;
    }

    public record CreatePollRequest(string? RoomId, string Question, List<string> Options);

    [HttpPost]
    public IActionResult Create([FromBody] CreatePollRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Question) || req.Options is null || req.Options.Count == 0)
            return BadRequest("Question and options are required.");

        // Tạo roomId nếu client không gửi
        var roomId = string.IsNullOrWhiteSpace(req.RoomId)
            ? GenerateRoomId()
            : req.RoomId.Trim();

        var poll = _pollService.CreatePoll(roomId, req.Question.Trim(), req.Options);

        return Ok(new
        {
            roomId = poll.RoomId,
            question = poll.Question,
            options = poll.Options
        });
    }

    [HttpGet("{roomId}")]
    public IActionResult Get(string roomId)
    {
        var poll = _pollService.GetPoll(roomId);
        return poll is null ? NotFound() : Ok(poll);
    }

    private static string GenerateRoomId()
    {
        // 6 ký tự chữ + số
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var rng = Random.Shared;
        return new string(Enumerable.Range(0, 6).Select(_ => chars[rng.Next(chars.Length)]).ToArray());
    }
}

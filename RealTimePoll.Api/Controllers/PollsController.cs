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
    public record JoinPollRequest(string RoomId, string? Password);

    public record CreatePollRequest(string? RoomId, string Question, List<string> Options, string? Password);

    [HttpPost]
    public IActionResult Create([FromBody] CreatePollRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Question) || req.Options is null || req.Options.Count == 0)
            return BadRequest("Question and options are required.");

        // Tạo roomId nếu client không gửi
        var roomId = string.IsNullOrWhiteSpace(req.RoomId)
            ? GenerateRoomId()
            : req.RoomId.Trim();

        var poll = _pollService.CreatePoll(roomId, req.Question.Trim(), req.Options, req.Password);

        return Ok(new
        {
            roomId = poll.RoomId,
            question = poll.Question,
            options = poll.Options,
            isPrivate = poll.IsPrivate
        });
    }

    [HttpPost("join")]
    public IActionResult Join([FromBody] JoinPollRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.RoomId))
            return BadRequest(new { 
                success = false, 
                message = "RoomId is required.",
                errorCode = "MISSING_ROOM_ID"
            });

        var poll = _pollService.JoinPoll(req.RoomId.Trim(), req.Password);
        
        if (poll == null)
        {
            // Kiểm tra xem phòng có tồn tại không
            var existingPoll = _pollService.GetPoll(req.RoomId.Trim());
            if (existingPoll == null)
            {
                return NotFound(new { 
                    success = false, 
                    message = "Poll room not found.",
                    errorCode = "ROOM_NOT_FOUND"
                });
            }
            else
            {
                return Unauthorized(new { 
                    success = false, 
                    message = "Incorrect password for private room.",
                    errorCode = "WRONG_PASSWORD"
                });
            }
        }

        return Ok(new
        {
            success = true,
            message = "Successfully joined the poll room.",
            data = new
            {
                roomId = poll.RoomId,
                question = poll.Question,
                options = poll.Options,
                isPrivate = poll.IsPrivate,
                isClosed = poll.IsClosed,
                createdAt = poll.CreatedAt
            }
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
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var rng = Random.Shared;
        return new string(Enumerable.Range(0, 6).Select(_ => chars[rng.Next(chars.Length)]).ToArray());
    }
}

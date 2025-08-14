using Microsoft.AspNetCore.Mvc;
using RealTimePoll.Application.Services;

namespace RealTimePoll.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PollsController : ControllerBase
{
    private readonly PollService _pollService;
    private readonly UserService _userService;

    public PollsController(PollService pollService, UserService userService)
    {
        _pollService = pollService;
        _userService = userService;
    }
    public record JoinPollRequest(string RoomId, string? Password);

    public record CreatePollRequest(string? RoomId, string Question, List<string> Options, string? Password);

    public record CheckRoomRequest(string RoomId);

    [HttpPost("check-room")]
    public IActionResult CheckRoom([FromBody] CheckRoomRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.RoomId))
            return BadRequest(new { 
                success = false, 
                message = "RoomId is required.",
                errorCode = "MISSING_ROOM_ID"
            });

        var userId = _userService.GetOrCreateUserId();

        var poll = _pollService.GetPoll(req.RoomId.Trim());
        if (poll == null)
        {
            return NotFound(new { 
                success = false, 
                message = "Phòng không tồn tại. Vui lòng kiểm tra lại mã phòng.",
                errorCode = "ROOM_NOT_FOUND"
            });
        }

        return Ok(new {
            success = true,
            message = "Phòng tồn tại",
            data = new {
                roomId = poll.RoomId,
                question = poll.Question,
                isPrivate = poll.IsPrivate,
                requiresPassword = poll.IsPrivate,
                userId = userId,
                isClosed = poll.IsClosed
            }
        });
    }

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

        // Lấy hoặc tạo userId từ cookie (tự động xử lý)
        var userId = _userService.GetOrCreateUserId();

        var result = _pollService.JoinPollWithUserInfo(req.RoomId.Trim(), req.Password);
        
        if (result == null)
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
                    message = "Mật khẩu không đúng. Vui lòng thử lại.",
                    errorCode = "WRONG_PASSWORD"
                });
            }
        }

        var joinResult = (dynamic)result;
        var poll = joinResult.poll;

        return Ok(new
        {
            success = true,
            message = joinResult.isNewUser ? "Chào mừng bạn lần đầu tham gia!" : "Chào mừng bạn quay lại!",
            data = new
            {
                roomId = poll.RoomId,
                question = poll.Question,
                options = poll.Options,
                isPrivate = poll.IsPrivate,
                isClosed = poll.IsClosed,
                createdAt = poll.CreatedAt,
                userId = joinResult.userId,
                isReturningUser = joinResult.isReturningUser,
                isNewUser = joinResult.isNewUser
            }
        });
    }

    [HttpGet("{roomId}")]
    public IActionResult Get(string roomId)
    {
        var poll = _pollService.GetPoll(roomId);
        return poll is null ? NotFound() : Ok(poll);
    }
    [HttpGet("public")]
    public IActionResult GetPublicPolls()
    {
        var polls = _pollService.GetPublicPolls();
        return Ok(polls);
    }
    [HttpGet("{roomId}/details")]
    public IActionResult GetDetails(string roomId)
    {
        var pollDetails = _pollService.GetPollDetails(roomId);
        if (pollDetails == null)
            return NotFound(new { 
                success = false, 
                message = "Poll not found.",
                errorCode = "ROOM_NOT_FOUND"
            });

        return Ok(new { 
            success = true, 
            data = pollDetails 
        });
    }

    private static string GenerateRoomId()
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var rng = Random.Shared;
        return new string(Enumerable.Range(0, 6).Select(_ => chars[rng.Next(chars.Length)]).ToArray());
    }
}

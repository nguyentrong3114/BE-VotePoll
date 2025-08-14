using Microsoft.AspNetCore.SignalR;
using RealTimePoll.Application.Services;

namespace RealTimePoll.Api.Hubs;

public class PollHub : Hub
{
    private readonly PollService _pollService;

    public PollHub(PollService pollService)
    {
        _pollService = pollService;
    }

    public async Task<object> JoinRoom(string roomId, string? password = null)
    {
        try
        {
            var poll = _pollService.JoinPoll(roomId, password);
            if (poll == null)
            {
                // Kiểm tra xem phòng có tồn tại không
                var existingPoll = _pollService.GetPoll(roomId);
                if (existingPoll == null)
                {
                    await Clients.Caller.SendAsync("JoinError", new { 
                        message = "Poll room not found.",
                        errorCode = "ROOM_NOT_FOUND"
                    });
                    return new { 
                        success = false, 
                        message = "Phòng không tồn tại hoặc mã phòng không đúng" 
                    };
                }
                else
                {
                    await Clients.Caller.SendAsync("JoinError", new { 
                        message = "Incorrect password for private room.",
                        errorCode = "WRONG_PASSWORD"
                    });
                    return new { 
                        success = false, 
                        requiresPassword = true,
                        message = "Phòng này yêu cầu mật khẩu hoặc mật khẩu không đúng" 
                    };
                }
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            await Clients.Caller.SendAsync("PollUpdated", new {
                question = poll.Question,
                options = poll.Options
            });
            await Clients.Caller.SendAsync("JoinSuccess", new { 
                message = "Successfully joined the poll room.",
                roomId = poll.RoomId
            });

            return new { 
                success = true, 
                poll = new {
                    question = poll.Question,
                    options = poll.Options
                }
            };
        }
        catch (Exception)
        {
            await Clients.Caller.SendAsync("JoinError", new { 
                message = "Server error occurred.",
                errorCode = "SERVER_ERROR"
            });
            return new { 
                success = false, 
                message = "Lỗi từ server. Vui lòng thử lại sau." 
            };
        }
    }

    // Client gửi vote
    public async Task<bool> Vote(string roomId, string option)
    {
        try
        {
            var poll = _pollService.Vote(roomId, option);
            if (poll != null)
            {
                await Clients.Group(roomId).SendAsync("PollUpdated", new {
                    question = poll.Question,
                    options = poll.Options
                });
                return true;
            }
            return false;
        }
        catch (Exception)
        {
            return false;
        }
    }
}

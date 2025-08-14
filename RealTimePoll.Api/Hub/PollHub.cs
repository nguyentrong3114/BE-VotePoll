using Microsoft.AspNetCore.SignalR;
using RealTimePoll.Application.Services;

namespace RealTimePoll.Api.Hubs;

public class PollHub : Hub
{
    private readonly PollService _pollService;
    private readonly UserService _userService;

    public PollHub(PollService pollService, UserService userService)
    {
        _pollService = pollService;
        _userService = userService;
    }

    public object CheckRoom(string roomId)
    {
        try
        {
            var userId = _userService.GetOrCreateUserId();

            var poll = _pollService.GetPoll(roomId);
            if (poll == null)
            {
                return new { 
                    success = false, 
                    message = "Phòng không tồn tại. Vui lòng kiểm tra lại mã phòng.",
                    errorCode = "ROOM_NOT_FOUND"
                };
            }

            return new {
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
            };
        }
        catch (Exception)
        {
            return new { 
                success = false, 
                message = "Lỗi từ server. Vui lòng thử lại sau.",
                errorCode = "SERVER_ERROR"
            };
        }
    }

    public async Task<object> JoinRoom(string roomId, string? password = null)
    {
        try
        {
            // Lấy hoặc tạo userId từ cookie (tự động xử lý)
            var userId = _userService.GetOrCreateUserId();

            var result = _pollService.JoinPollWithUserInfo(roomId, password);
            if (result == null)
            {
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
                        message = "Mật khẩu không đúng. Vui lòng thử lại." 
                    };
                }
            }

            var joinResult = (dynamic)result;
            var poll = joinResult.poll;
            var resultUserId = joinResult.userId;
            var isNewUser = joinResult.isNewUser;

            await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
            
            // Gửi thông tin poll cập nhật
            await Clients.Caller.SendAsync("PollUpdated", new {
                question = poll.Question,
                options = poll.Options
            });
            
            // Thông báo có người join cho tất cả trong room
            await Clients.Group(roomId).SendAsync("ParticipantJoined", new {
                userId = resultUserId,
                participants = poll.Participants,
                participantCount = poll.Participants.Count,
                isNewUser = isNewUser,
                message = isNewUser ? $"Người dùng mới {resultUserId} đã tham gia" : $"Người dùng {resultUserId} đã quay lại"
            });
            
            await Clients.Caller.SendAsync("JoinSuccess", new { 
                message = isNewUser ? "Chào mừng bạn lần đầu tham gia!" : "Chào mừng bạn quay lại!",
                roomId = poll.RoomId,
                userId = resultUserId,
                isNewUser = isNewUser
            });

            return new { 
                success = true, 
                poll = new {
                    question = poll.Question,
                    options = poll.Options,
                    participants = poll.Participants,
                    participantCount = poll.Participants.Count
                },
                userId = resultUserId,
                isNewUser = isNewUser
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
                var pollDetails = _pollService.GetPollDetails(roomId);
                
                await Clients.Group(roomId).SendAsync("PollUpdated", new {
                    question = poll.Question,
                    options = poll.Options
                });
                
                await Clients.Group(roomId).SendAsync("VoteDetailsUpdated", pollDetails);
                
                return true;
            }
            return false;
        }
        catch (Exception)
        {
            return false;
        }
    }

    // Người dùng rời phòng
    public async Task LeaveRoom(string roomId)
    {
        try
        {
            var poll = _pollService.LeavePoll(roomId);
            if (poll != null)
            {
                var userId = _userService.GetUserIdFromCookie();
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomId);
                
                // Thông báo có người rời room
                await Clients.Group(roomId).SendAsync("ParticipantLeft", new {
                    userId = userId,
                    participants = poll.Participants,
                    participantCount = poll.Participants.Count
                });
                
                // Cập nhật vote nếu có thay đổi
                await Clients.Group(roomId).SendAsync("PollUpdated", new {
                    question = poll.Question,
                    options = poll.Options
                });
            }
        }
        catch (Exception)
        {
            // Ignore errors when leaving
        }
    }

    // Lấy chi tiết poll cho host
    public object? GetPollDetails(string roomId)
    {
        try
        {
            return _pollService.GetPollDetails(roomId);
        }
        catch (Exception)
        {
            return null;
        }
    }
}

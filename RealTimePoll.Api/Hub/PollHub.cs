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

    public async Task JoinRoom(string roomId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, roomId);
        var poll = _pollService.GetPoll(roomId);
        if (poll != null)
        {
            await Clients.Caller.SendAsync("PollUpdated", poll);
        }
    }

    // Client gửi vote
    public async Task Vote(string roomId, string option)
    {
        var poll = _pollService.Vote(roomId, option);
        if (poll != null)
        {
            await Clients.Group(roomId).SendAsync("PollUpdated", poll);
        }
    }
}

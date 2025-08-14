using RealTimePoll.Application.Interfaces;
using RealTimePoll.Domain.Entities;

namespace RealTimePoll.Application.Services;

public class PollService
{
    private readonly IPollRepository _pollRepository;

    public PollService(IPollRepository pollRepository)
    {
        _pollRepository = pollRepository;
    }

    public Poll CreatePoll(string roomId, string question, IEnumerable<string> options, string? password = null)
    {
        var poll = new Poll(roomId, question, options, password);
        _pollRepository.SavePoll(poll);
        return poll;
    }

    public Poll? GetPoll(string roomId)
    {
        return _pollRepository.GetPoll(roomId);
    }
    public Poll? JoinPoll(string roomId, string? password = null)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return null;
        if (poll.IsPrivate && !poll.ValidatePassword(password)) return null;
        return poll;
    }

    public Poll? Vote(string roomId, string option)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return null;

        poll.Vote(option);
        _pollRepository.SavePoll(poll);
        return poll;
    }

    public bool ValidatePollPassword(string roomId, string? password)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return false;
        return poll.ValidatePassword(password);
    }

    public bool ClosePoll(string roomId)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return false;
        poll.ClosePoll();
        _pollRepository.SavePoll(poll);
        return true;
    }

    public bool ReopenPoll(string roomId)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return false;
        poll.ReopenPoll();
        _pollRepository.SavePoll(poll);
        return true;
    }

    public bool IsPollClosed(string roomId)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return false;
        return poll.IsClosed;
    }

    public Dictionary<string, int>? GetPollResults(string roomId)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return null;
        return poll.Options;
    }
}

using RealTimePoll.Application.Interfaces;
using RealTimePoll.Domain.Entities;

namespace RealTimePoll.Infrastructure.Persistence;

public class InMemoryPollRepository : IPollRepository
{
    private readonly Dictionary<string, Poll> _polls = new();

    public void ClosePoll(string roomId)
    {
        if (_polls.TryGetValue(roomId, out var poll))
        {
            poll.ClosePoll();
        }
    }

    public void DeletePoll(string roomId)
    {
        _polls.Remove(roomId);
    }

    public IEnumerable<Poll> GetAllPolls()
    {
        return _polls.Values.ToList();
    }

    public Poll? GetPoll(string roomId)
    {
        _polls.TryGetValue(roomId, out var poll);
        return poll;
    }

    public IEnumerable<Poll> GetPublicPolls()
    {
        return _polls.Values.Where(p => !p.IsPrivate).ToList();
    }

    public void OpenPoll(string roomId)
    {
        if (_polls.TryGetValue(roomId, out var poll))
        {
            poll.ReopenPoll();
        }
    }

    public void SavePoll(Poll poll)
    {
        _polls[poll.RoomId] = poll;
    }

    public void UpdatePoll(Poll poll)
    {
        if (_polls.ContainsKey(poll.RoomId))
        {
            _polls[poll.RoomId] = poll;
        }
    }
}

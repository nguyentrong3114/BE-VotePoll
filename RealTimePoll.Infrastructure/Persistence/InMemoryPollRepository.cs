using RealTimePoll.Application.Interfaces;
using RealTimePoll.Domain.Entities;

namespace RealTimePoll.Infrastructure.Persistence;

public class InMemoryPollRepository : IPollRepository
{
    private readonly Dictionary<string, Poll> _polls = new();

    public void ClosePoll(string roomId)
    {
        throw new NotImplementedException();
    }

    public void DeletePoll(string roomId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<Poll> GetAllPolls()
    {
        throw new NotImplementedException();
    }

    public Poll? GetPoll(string roomId)
    {
        _polls.TryGetValue(roomId, out var poll);
        return poll;
    }

    public void OpenPoll(string roomId)
    {
        throw new NotImplementedException();
    }

    public void SavePoll(Poll poll)
    {
        _polls[poll.RoomId] = poll;
    }

    public void UpdatePoll(Poll poll)
    {
        throw new NotImplementedException();
    }
}

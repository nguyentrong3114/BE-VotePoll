using RealTimePoll.Domain.Entities;

namespace RealTimePoll.Application.Interfaces;

public interface IPollRepository
{
    Poll? GetPoll(string roomId);
    void SavePoll(Poll poll);
    void DeletePoll(string roomId);
    IEnumerable<Poll> GetAllPolls();
    IEnumerable<Poll> GetPublicPolls();
    void ClosePoll(string roomId);
    void OpenPoll(string roomId);
    void UpdatePoll(Poll poll);
}

using RealTimePoll.Application.Interfaces;
using RealTimePoll.Domain.Entities;

namespace RealTimePoll.Application.Services;

public class PollService
{
    private readonly IPollRepository _pollRepository;
    private readonly UserService _userService;

    public PollService(IPollRepository pollRepository, UserService userService)
    {
        _pollRepository = pollRepository;
        _userService = userService;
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

        // Lấy hoặc tạo userId từ cookie
        var userId = _userService.GetOrCreateUserId();

        poll.AddParticipant(userId);
        _pollRepository.SavePoll(poll);
        return poll;
    }

    public object? JoinPollWithUserInfo(string roomId, string? password = null, string userId = null)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return null;
        if (poll.IsPrivate && !poll.ValidatePassword(password)) return null;

        // Lấy hoặc tạo userId từ cookie
        var resolvedUserId = _userService.GetOrCreateUserId();
        var isReturningUser = poll.IsReturningUser(resolvedUserId);

        poll.AddParticipant(resolvedUserId);
        _pollRepository.SavePoll(poll);

        return new
        {
            poll = poll,
            userId = resolvedUserId,
            isReturningUser = isReturningUser,
            isNewUser = !isReturningUser
        };
    }

    public Poll? LeavePoll(string roomId, string? userId = null)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return null;

        // Sử dụng userId từ tham số hoặc lấy từ cookie
        var currentUserId = userId ?? _userService.GetUserIdFromCookie();
        if (currentUserId != null)
        {
            poll.RemoveParticipant(currentUserId);
            _pollRepository.SavePoll(poll);
        }
        return poll;
    }

    public Poll? Vote(string roomId, string option, string? userId = null)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return null;

        // Sử dụng userId từ tham số hoặc lấy từ cookie
        var currentUserId = userId ?? _userService.GetUserIdFromCookie();
        if (currentUserId != null)
        {
            poll.Vote(option, currentUserId);
            _pollRepository.SavePoll(poll);
        }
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

    public object? GetPollDetails(string roomId)
    {
        var poll = _pollRepository.GetPoll(roomId);
        if (poll == null) return null;

        return new
        {
            roomId = poll.RoomId,
            question = poll.Question,
            options = poll.Options,
            participants = poll.Participants,
            userVotes = poll.UserVotes,
            voteDetails = poll.GetVoteDetails(),
            isPrivate = poll.IsPrivate,
            isClosed = poll.IsClosed,
            createdAt = poll.CreatedAt,
            participantCount = poll.Participants.Count,
            totalVotes = poll.UserVotes.Count
        };
    }
    public IEnumerable<Poll> GetAllPolls()
    {
        return _pollRepository.GetAllPolls();
    }
    public IEnumerable<Poll> GetPublicPolls()
    {
        return _pollRepository.GetPublicPolls();
    }
}

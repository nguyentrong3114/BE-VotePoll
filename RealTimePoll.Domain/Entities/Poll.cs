using RealTimePoll.Domain.Exceptions;

namespace RealTimePoll.Domain.Entities;

public class Poll
{
    public string RoomId { get; private set; }
    public string Question { get; private set; }
    public Dictionary<string, int> Options { get; private set; }

    // Danh sách người tham gia phòng hiện tại
    public List<string> Participants { get; private set; } = new();
    
    // Lịch sử tất cả người từng tham gia (để kiểm tra returning user)
    public HashSet<string> AllTimeParticipants { get; private set; } = new();
    
    // Theo dõi ai đã vote gì: userId -> option
    public Dictionary<string, string> UserVotes { get; private set; } = new();
    
    public string? Password;
    public bool IsPrivate { get; private set; }
    public bool IsClosed { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; private set; }
    public Poll(string roomId, string question, IEnumerable<string> options, string? password = null)
    {
        if (string.IsNullOrWhiteSpace(roomId))
            throw new ArgumentException("RoomId cannot be empty.");

        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Question cannot be empty.");

        if (options == null || !options.Any())
            throw new ArgumentException("Poll must have at least one option.");
        if (options.Any(opt => string.IsNullOrWhiteSpace(opt)))
            throw new ArgumentException("Options cannot be empty.");
        if (options.Distinct().Count() != options.Count())
            throw new ArgumentException("Options must be unique.");
        RoomId = roomId;
        Question = question;
        Options = options.ToDictionary(opt => opt, _ => 0);
        Password = password;
        IsPrivate = !string.IsNullOrWhiteSpace(password);
    }
    public bool ValidatePassword(string? password)
    {
        if (!IsPrivate) return true;
        return Password != null && Password == password;
    }

    public void Vote(string option, string userId)
    {
        if (IsClosed)
            throw new InvalidOperationException("Poll is closed.");

        if (!Options.ContainsKey(option))
            throw new InvalidOptionException(option);

        // Nếu user đã vote trước đó, giảm số vote của option cũ
        if (UserVotes.ContainsKey(userId))
        {
            var oldOption = UserVotes[userId];
            Options[oldOption]--;
        }

        // Cập nhật vote mới
        UserVotes[userId] = option;
        Options[option]++;
    }

    public void AddParticipant(string userId)
    {
        if (!Participants.Contains(userId))
        {
            Participants.Add(userId);
        }
        // Luôn thêm vào lịch sử (HashSet tự động loại bỏ duplicate)
        AllTimeParticipants.Add(userId);
    }

    public bool IsReturningUser(string userId)
    {
        return AllTimeParticipants.Contains(userId);
    }

    public void RemoveParticipant(string userId)
    {
        Participants.Remove(userId);
        // Khi user rời phòng, xóa vote của họ
        if (UserVotes.ContainsKey(userId))
        {
            var option = UserVotes[userId];
            Options[option]--;
            UserVotes.Remove(userId);
        }
    }

    public Dictionary<string, List<string>> GetVoteDetails()
    {
        var voteDetails = new Dictionary<string, List<string>>();
        
        // Khởi tạo danh sách cho từng option
        foreach (var option in Options.Keys)
        {
            voteDetails[option] = new List<string>();
        }

        // Thêm user vào option họ đã vote
        foreach (var userVote in UserVotes)
        {
            voteDetails[userVote.Value].Add(userVote.Key);
        }

        return voteDetails;
    }
    public void ClosePoll()
    {
        if (IsClosed)
            throw new InvalidOperationException("Poll is already closed.");

        IsClosed = true;
    }

    public void ReopenPoll()
    {
        if (!IsClosed)
            throw new InvalidOperationException("Poll is already open.");

        IsClosed = false;
    }
}

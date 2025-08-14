using RealTimePoll.Domain.Exceptions;

namespace RealTimePoll.Domain.Entities;

public class Poll
{
    public string RoomId { get; private set; }
    public string Question { get; private set; }
    public Dictionary<string, int> Options { get; private set; }
    
    public List<string> Voters { get; private set; } = new();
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

    public void Vote(string option)
    {
        if (IsClosed)
            throw new InvalidOperationException("Poll is closed.");

        if (!Options.ContainsKey(option))
            throw new InvalidOptionException(option);

        Options[option]++;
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

using RealTimePoll.Domain.Exceptions;

namespace RealTimePoll.Domain.Entities;

public class Poll
{
    public string RoomId { get; private set; }
    public string Question { get; private set; }
    public Dictionary<string, int> Options { get; private set; }

    public Poll(string roomId, string question, IEnumerable<string> options)
    {
        if (string.IsNullOrWhiteSpace(roomId))
            throw new ArgumentException("RoomId cannot be empty.");

        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Question cannot be empty.");

        if (options == null || !options.Any())
            throw new ArgumentException("Poll must have at least one option.");

        RoomId = roomId;
        Question = question;
        Options = options.ToDictionary(opt => opt, _ => 0);
    }

    public void Vote(string option)
    {
        if (!Options.ContainsKey(option))
            throw new InvalidOptionException(option);

        Options[option]++;
    }
}

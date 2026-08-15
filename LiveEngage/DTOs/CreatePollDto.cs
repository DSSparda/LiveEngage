namespace LiveEngage.DTOs;

public class CreatePollDto
{
    public int SessionId { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
}
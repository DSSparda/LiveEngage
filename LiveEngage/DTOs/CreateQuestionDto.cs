namespace LiveEngage.DTOs;

public class CreateQuestionDto
{
    public int SessionId { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool IsAnonymous { get; set; } = true;
}
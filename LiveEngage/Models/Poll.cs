using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiveEngage.Models;

public class Poll
{
    [Key]
    public int Id { get; set; }
    
    [ForeignKey("Session")]
    public int SessionId { get; set; }
    public ClassroomSession Session { get; set; } = null!;
    
    [Required]
    public string QuestionText { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<PollOption>? Options { get; set; }
    public ICollection<PollVote>? Votes { get; set; }
}
using System.ComponentModel.DataAnnotations;

namespace LiveEngage.Models;

public class User
{
    [Key]
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "Student"; // "Instructor" or "Student"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public ICollection<ClassroomSession>? Sessions { get; set; }
    public ICollection<Question>? Questions { get; set; }
    public ICollection<PollVote>? PollVotes { get; set; }
}
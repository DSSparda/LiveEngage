using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiveEngage.Models;

public class Question
{
    [Key]
    public int Id { get; set; }
    
    [ForeignKey("Session")]
    public int SessionId { get; set; }
    public ClassroomSession Session { get; set; } = null!;
    
    [ForeignKey("User")]
    public int? UserId { get; set; } // null = anonymous
    public User? User { get; set; }
    
    [Required]
    public string Content { get; set; } = string.Empty;
    public bool IsAnonymous { get; set; } = true;
    public bool IsAnswered { get; set; } = false;
    public int Upvotes { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
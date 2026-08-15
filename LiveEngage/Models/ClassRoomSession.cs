using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiveEngage.Models;

public class ClassroomSession
{
    [Key]
    public int Id { get; set; }
    
    [ForeignKey("Instructor")]
    public int InstructorId { get; set; }
    public User Instructor { get; set; } = null!;
    
    [Required, MaxLength(6)]
    public string AccessCode { get; set; } = string.Empty;
    public string Title { get; set; } = "Classroom Session";
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Question>? Questions { get; set; }
    public ICollection<Poll>? Polls { get; set; }
}
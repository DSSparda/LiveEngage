using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiveEngage.Models;

public class PollVote
{
    [Key]
    public int Id { get; set; }
    
    [ForeignKey("Poll")]
    public int PollId { get; set; }
    public Poll Poll { get; set; } = null!;
    
    [ForeignKey("User")]
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    
    [ForeignKey("PollOption")]
    public int OptionId { get; set; }
    public PollOption Option { get; set; } = null!;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
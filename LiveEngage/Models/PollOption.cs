using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LiveEngage.Models;

public class PollOption
{
    [Key]
    public int Id { get; set; }
    
    [ForeignKey("Poll")]
    public int PollId { get; set; }
    public Poll Poll { get; set; } = null!;
    
    [Required]
    public string OptionText { get; set; } = string.Empty;
    public int VoteCount { get; set; } = 0; // denormalized for quick results
}
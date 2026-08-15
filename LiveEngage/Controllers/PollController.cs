using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LiveEngage.Data;
using LiveEngage.DTOs;
using LiveEngage.Models;
using System.Security.Claims;

namespace LiveEngage.Controllers;

[ApiController]
[Route("api/polls")]
public class PollController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public PollController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreatePoll(CreatePollDto dto)
    {
        var session = await _context.ClassroomSessions.FindAsync(dto.SessionId);
        if (session == null) return BadRequest("Invalid session.");

        var poll = new Poll
        {
            SessionId = dto.SessionId,
            QuestionText = dto.QuestionText,
            IsActive = true
        };
        _context.Polls.Add(poll);
        await _context.SaveChangesAsync();

        foreach (var opt in dto.Options)
        {
            _context.PollOptions.Add(new PollOption { PollId = poll.Id, OptionText = opt });
        }
        await _context.SaveChangesAsync();
        return Ok(new { poll.Id, poll.QuestionText });
    }

    [Authorize]
    [HttpPost("{pollId}/vote")]
    public async Task<IActionResult> Vote(int pollId, VoteDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var poll = await _context.Polls.FindAsync(pollId);
        if (poll == null || !poll.IsActive) return BadRequest("Poll is not active.");

        var existing = await _context.PollVotes
            .FirstOrDefaultAsync(v => v.PollId == pollId && v.UserId == userId);
        if (existing != null) return BadRequest("You have already voted in this poll.");

        var option = await _context.PollOptions.FindAsync(dto.OptionId);
        if (option == null || option.PollId != pollId) return BadRequest("Invalid option.");

        var vote = new PollVote
        {
            PollId = pollId,
            UserId = userId,
            OptionId = dto.OptionId
        };
        _context.PollVotes.Add(vote);
        option.VoteCount++;
        await _context.SaveChangesAsync();
        return Ok(new { message = "Vote recorded." });
    }

    [HttpGet("{pollId}/results")]
    public async Task<IActionResult> GetResults(int pollId)
    {
        var options = await _context.PollOptions
            .Where(o => o.PollId == pollId)
            .Select(o => new { o.Id, o.OptionText, o.VoteCount })
            .ToListAsync();
        return Ok(options);
    }

    [Authorize]
    [HttpPut("{pollId}/close")]
    public async Task<IActionResult> ClosePoll(int pollId)
    {
        var poll = await _context.Polls.FindAsync(pollId);
        if (poll == null) return NotFound();
        poll.IsActive = false;
        await _context.SaveChangesAsync();
        return Ok(new { poll.IsActive });
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LiveEngage.Data;
using LiveEngage.DTOs;
using LiveEngage.Models;
using System.Security.Claims;

namespace LiveEngage.Controllers;

[ApiController]
[Route("api/questions")]
public class QuestionController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public QuestionController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> PostQuestion(CreateQuestionDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var session = await _context.ClassroomSessions.FindAsync(dto.SessionId);
        if (session == null) return BadRequest("Invalid session.");

        var question = new Question
        {
            SessionId = dto.SessionId,
            UserId = dto.IsAnonymous ? null : userId,
            Content = dto.Content,
            IsAnonymous = dto.IsAnonymous
        };
        _context.Questions.Add(question);
        await _context.SaveChangesAsync();
        return Ok(new { question.Id, question.Content, question.Upvotes, question.IsAnswered });
    }

    [HttpGet("session/{sessionId}")]
    public async Task<IActionResult> GetQuestions(int sessionId)
    {
        var questions = await _context.Questions
            .Where(q => q.SessionId == sessionId)
            .OrderByDescending(q => q.Upvotes)
            .Select(q => new
            {
                q.Id,
                q.Content,
                q.Upvotes,
                q.IsAnswered,
                q.IsAnonymous,
                q.CreatedAt
            })
            .ToListAsync();
        return Ok(questions);
    }

    [Authorize]
    [HttpPut("{id}/upvote")]
    public async Task<IActionResult> UpvoteQuestion(int id)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question == null) return NotFound();
        question.Upvotes++;
        await _context.SaveChangesAsync();
        return Ok(new { question.Upvotes });
    }

    [Authorize]
    [HttpPut("{id}/answer")]
    public async Task<IActionResult> MarkAnswered(int id)
    {
        var question = await _context.Questions.FindAsync(id);
        if (question == null) return NotFound();
        question.IsAnswered = true;
        await _context.SaveChangesAsync();
        return Ok(new { question.IsAnswered });
    }
}
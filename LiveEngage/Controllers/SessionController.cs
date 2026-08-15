using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LiveEngage.Data;
using LiveEngage.DTOs;
using LiveEngage.Models;
using System.Security.Claims;

namespace LiveEngage.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public SessionController(ApplicationDbContext context)
    {
        _context = context;
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<IActionResult> CreateSession(CreateSessionDto dto)
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var instructor = await _context.Users.FindAsync(userId);
        if (instructor == null) return Unauthorized();

        var accessCode = GenerateUniqueCode();
        var session = new ClassroomSession
        {
            InstructorId = userId,
            AccessCode = accessCode,
            Title = dto.Title,
            IsActive = true
        };
        _context.ClassroomSessions.Add(session);
        await _context.SaveChangesAsync();
        return Ok(new { session.Id, session.AccessCode, session.Title });
    }

    [HttpPost("join/{code}")]
    public async Task<IActionResult> JoinSession(string code)
    {
        var session = await _context.ClassroomSessions
            .FirstOrDefaultAsync(s => s.AccessCode == code && s.IsActive);
        if (session == null) return NotFound("Invalid or inactive session code.");
        return Ok(new { session.Id, session.Title, session.InstructorId });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetSession(int id)
    {
        var session = await _context.ClassroomSessions.FindAsync(id);
        if (session == null) return NotFound();
        return Ok(session);
    }

    private string GenerateUniqueCode()
    {
        var random = new Random();
        string code;
        do
        {
            code = random.Next(100000, 999999).ToString();
        } while (_context.ClassroomSessions.Any(s => s.AccessCode == code));
        return code;
    }
}
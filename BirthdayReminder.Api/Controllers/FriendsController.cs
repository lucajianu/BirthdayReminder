using System.Security.Claims;
using BirthdayReminder.Api.Data;
using BirthdayReminder.Api.DTOs.Friends;
using BirthdayReminder.Api.DTOs.Gifts;
using BirthdayReminder.Api.Helpers;
using BirthdayReminder.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BirthdayReminder.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FriendsController : ControllerBase
{
    private readonly AppDbContext _db;

    public FriendsController(AppDbContext db)
    {
        _db = db;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException();

    // GET api/friends
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var friends = await _db.Friends
            .Include(f => f.Gifts)
            .Where(f => f.UserId == CurrentUserId)
            .OrderBy(f => f.Name)
            .ToListAsync();

        return Ok(friends.Select(ToDto));
    }

    // GET api/friends/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var friend = await _db.Friends
            .Include(f => f.Gifts)
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == CurrentUserId);

        if (friend == null) return NotFound();
        return Ok(ToDto(friend));
    }

    // POST api/friends
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UpsertFriendRequest request)
    {
        var friend = new Friend
        {
            Name = request.Name,
            BirthDate = DateTime.SpecifyKind(request.BirthDate, DateTimeKind.Utc),
            UserId = CurrentUserId
        };

        _db.Friends.Add(friend);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = friend.Id }, ToDto(friend));
    }

    // PUT api/friends/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpsertFriendRequest request)
    {
        var friend = await _db.Friends
            .Include(f => f.Gifts)
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == CurrentUserId);

        if (friend == null) return NotFound();

        friend.Name = request.Name;
        friend.BirthDate = DateTime.SpecifyKind(request.BirthDate, DateTimeKind.Utc);

        await _db.SaveChangesAsync();
        return Ok(ToDto(friend));
    }

    // DELETE api/friends/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var friend = await _db.Friends
            .FirstOrDefaultAsync(f => f.Id == id && f.UserId == CurrentUserId);

        if (friend == null) return NotFound();

        _db.Friends.Remove(friend);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    public static FriendDto ToDto(Friend f) => new()
    {
        Id = f.Id,
        Name = f.Name,
        BirthDate = f.BirthDate,
        DaysUntilBirthday = BirthdayHelper.DaysUntilNextBirthday(f.BirthDate),
        Gifts = f.Gifts.Select(g => new GiftItemDto
        {
            Id = g.Id,
            Name = g.Name,
            EstimatedValue = g.EstimatedValue,
            Direction = g.Direction.ToString()
        }).ToList(),
        TotalTheyGaveMe = f.Gifts
            .Where(g => g.Direction == GiftDirection.TheyGaveMe)
            .Sum(g => g.EstimatedValue),
        TotalIGaveThem = f.Gifts
            .Where(g => g.Direction == GiftDirection.IGaveThem)
            .Sum(g => g.EstimatedValue)
    };
}

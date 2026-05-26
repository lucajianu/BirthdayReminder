using System.Security.Claims;
using BirthdayReminder.Api.Data;
using BirthdayReminder.Api.DTOs.Gifts;
using BirthdayReminder.Api.Models;
using BirthdayReminder.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BirthdayReminder.Api.Controllers;

[ApiController]
[Authorize]
public class GiftsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PriceEstimateService _priceService;

    public GiftsController(AppDbContext db, PriceEstimateService priceService)
    {
        _db = db;
        _priceService = priceService;
    }

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue("sub")
        ?? throw new UnauthorizedAccessException();

    // ── Gift CRUD ─────────────────────────────────────────────────────────────

    // GET api/friends/{friendId}/gifts
    [HttpGet("api/friends/{friendId}/gifts")]
    public async Task<IActionResult> GetGifts(int friendId)
    {
        var friend = await _db.Friends
            .Include(f => f.Gifts)
            .FirstOrDefaultAsync(f => f.Id == friendId && f.UserId == CurrentUserId);

        if (friend == null) return NotFound();

        return Ok(friend.Gifts.Select(g => new GiftItemDto
        {
            Id = g.Id,
            Name = g.Name,
            EstimatedValue = g.EstimatedValue,
            Direction = g.Direction.ToString()
        }));
    }

    // POST api/friends/{friendId}/gifts
    [HttpPost("api/friends/{friendId}/gifts")]
    public async Task<IActionResult> AddGift(int friendId, [FromBody] UpsertGiftItemRequest request)
    {
        var friend = await _db.Friends
            .FirstOrDefaultAsync(f => f.Id == friendId && f.UserId == CurrentUserId);

        if (friend == null) return NotFound();

        if (!Enum.TryParse<GiftDirection>(request.Direction, out var direction))
            return BadRequest(new { message = "Direction must be 'TheyGaveMe' or 'IGaveThem'." });

        var gift = new GiftItem
        {
            Name = request.Name,
            EstimatedValue = request.EstimatedValue,
            Direction = direction,
            FriendId = friendId
        };

        _db.GiftItems.Add(gift);
        await _db.SaveChangesAsync();

        return Ok(new GiftItemDto
        {
            Id = gift.Id,
            Name = gift.Name,
            EstimatedValue = gift.EstimatedValue,
            Direction = gift.Direction.ToString()
        });
    }

    // PUT api/friends/{friendId}/gifts/{giftId}
    [HttpPut("api/friends/{friendId}/gifts/{giftId}")]
    public async Task<IActionResult> UpdateGift(int friendId, int giftId, [FromBody] UpsertGiftItemRequest request)
    {
        var gift = await _db.GiftItems
            .Include(g => g.Friend)
            .FirstOrDefaultAsync(g => g.Id == giftId && g.FriendId == friendId && g.Friend!.UserId == CurrentUserId);

        if (gift == null) return NotFound();

        if (!Enum.TryParse<GiftDirection>(request.Direction, out var direction))
            return BadRequest(new { message = "Direction must be 'TheyGaveMe' or 'IGaveThem'." });

        gift.Name = request.Name;
        gift.EstimatedValue = request.EstimatedValue;
        gift.Direction = direction;

        await _db.SaveChangesAsync();

        return Ok(new GiftItemDto
        {
            Id = gift.Id,
            Name = gift.Name,
            EstimatedValue = gift.EstimatedValue,
            Direction = gift.Direction.ToString()
        });
    }

    // DELETE api/friends/{friendId}/gifts/{giftId}
    [HttpDelete("api/friends/{friendId}/gifts/{giftId}")]
    public async Task<IActionResult> DeleteGift(int friendId, int giftId)
    {
        var gift = await _db.GiftItems
            .Include(g => g.Friend)
            .FirstOrDefaultAsync(g => g.Id == giftId && g.FriendId == friendId && g.Friend!.UserId == CurrentUserId);

        if (gift == null) return NotFound();

        _db.GiftItems.Remove(gift);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // ── Price Estimation ──────────────────────────────────────────────────────

    // GET api/gifts/price-estimate?query=vinyl+record
    [HttpGet("api/gifts/price-estimate")]
    public async Task<IActionResult> EstimatePrice([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return BadRequest(new { message = "Query is required." });

        var results = await _priceService.SearchPricesAsync(query);
        return Ok(results);
    }
}

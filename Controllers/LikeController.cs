using Microsoft.AspNetCore.Mvc;
using Social_Media.Models;
using Social_Media.Services;

namespace Social_Media.Controllers;

[ApiController]
[Route("[controller]")]
public class LikeController : ControllerBase
{
    private readonly LikeService _likeService;

    public LikeController(LikeService likeService)
    {
        _likeService = likeService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Like>>> GetLikes()
    {
        var likes = await _likeService.GetLikesAsync();
        return Ok(likes);
    }

    [HttpGet("post/{postId}")]
    public async Task<ActionResult<IEnumerable<Like>>> GetLikesByPost(int postId)
    {
        var likes = await _likeService.GetLikesByPostIdAsync(postId);
        return Ok(likes);
    }

    [HttpGet("post/{postId}/count")]
    public async Task<ActionResult<int>> GetLikesCount(int postId)
    {
        var count = await _likeService.GetLikesCountByPostIdAsync(postId);
        return Ok(count);
    }

    [HttpPost]
    public async Task<ActionResult<Like>> CreateLike(Like like)
    {
        try
        {
            var createdLike = await _likeService.CreateLikeAsync(like);
            return CreatedAtAction(nameof(GetLikes), new { id = createdLike.LikeID }, createdLike);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("user/{userId}/post/{postId}")]
    public async Task<IActionResult> DeleteLike(int userId, int postId)
    {
        var success = await _likeService.DeleteLikeAsync(userId, postId);
        if (!success)
            return NotFound("Like not found.");

        return NoContent();
    }
}

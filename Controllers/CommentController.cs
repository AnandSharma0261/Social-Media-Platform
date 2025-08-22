using Microsoft.AspNetCore.Mvc;
using Social_Media.Models;
using Social_Media.Services;

namespace Social_Media.Controllers;

[ApiController]
[Route("[controller]")]
public class CommentController : ControllerBase
{
    private readonly CommentService _commentService;

    public CommentController(CommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Comment>>> GetComments()
    {
        var comments = await _commentService.GetCommentsAsync();
        return Ok(comments);
    }

    [HttpGet("post/{postId}")]
    public async Task<ActionResult<IEnumerable<Comment>>> GetCommentsByPost(int postId)
    {
        var comments = await _commentService.GetCommentsByPostIdAsync(postId);
        return Ok(comments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Comment>> GetComment(int id)
    {
        var comment = await _commentService.GetCommentByIdAsync(id);
        if (comment == null)
            return NotFound();

        return Ok(comment);
    }

    [HttpPost]
    public async Task<ActionResult> CreateComment(Comment comment)
    {
        var result = await _commentService.CreateCommentAsync(comment);
        
        if (!result.Success)
            return BadRequest(result.Message);

        return CreatedAtAction(nameof(GetComment), new { id = result.Comment!.CommentID }, result.Comment);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateComment(int id, Comment comment)
    {
        var result = await _commentService.UpdateCommentAsync(id, comment);
        
        if (!result.Success)
        {
            if (result.Message == "Comment not found.")
                return NotFound(result.Message);
            return BadRequest(result.Message);
        }

        return Ok(result.Comment);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        var success = await _commentService.DeleteCommentAsync(id);
        if (!success)
            return NotFound("Comment not found.");

        return NoContent();
    }

    [HttpGet("post/{postId}/count")]
    public async Task<ActionResult<int>> GetCommentsCount(int postId)
    {
        var count = await _commentService.GetCommentsCountByPostIdAsync(postId);
        return Ok(count);
    }
}

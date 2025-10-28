using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GroupUsersController : ControllerBase
{
    private readonly GroupUserService _service;

    public GroupUsersController(GroupUserService service)
    {
        _service = service;
    }

    [HttpPost("join")]
    public async Task<IActionResult> Join([FromQuery] int userId, [FromQuery] int groupId)
    {
        var joined = await _service.JoinGroupAsync(userId, groupId);
        if (!joined) return Conflict("User already in group");
        return Ok("User joined group");
    }

    [HttpDelete("leave")]
    public async Task<IActionResult> Leave([FromQuery] int userId, [FromQuery] int groupId)
    {
        var left = await _service.LeaveGroupAsync(userId, groupId);
        if (!left) return NotFound("User not in group");
        return Ok("User left group");
    }

    [HttpGet("user/{userId}/groups")]
    public async Task<IActionResult> GetUserGroups(int userId)
    {
        var groups = await _service.GetUserGroupsAsync(userId);
        return Ok(groups);
    }

    [HttpGet("group/{groupId}/members")]
    public async Task<IActionResult> GetGroupMembers(int groupId)
    {
        var members = await _service.GetGroupMembersAsync(groupId);
        return Ok(members);
    }
}

using Business_Layer;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GroupsController : ControllerBase
{
    private readonly GroupService _service;

    public GroupsController(GroupService service)
    {
        _service = service;
    }

    [HttpPost("create-group")]
    public async Task<IActionResult> Create([FromQuery] string name)
    {
        var group = await _service.CreateGroupAsync(name);
        return Ok(group);
    }

    [HttpGet("get-groups")]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _service.GetAllGroupsAsync());
    }

    [HttpGet("get-group")]
    public async Task<IActionResult> Get(int id)
    {
        var group = await _service.GetGroupByIdAsync(id);
        if (group == null) return NotFound();
        return Ok(group);
    }

    [HttpPut("change-name")]
    public async Task<IActionResult> Update(int id, [FromQuery] string newName)
    {
        var updated = await _service.UpdateGroupNameAsync(id, newName);
        if (!updated) return NotFound();
        return Ok("Group updated");
    }

    [HttpDelete("delete-group")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteGroupAsync(id);
        if (!deleted) return NotFound();
        return Ok("Group deleted");
    }
  
}

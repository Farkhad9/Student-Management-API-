using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementApi.Dtos.GroupDtos;
using StudentManagementApi.Interfaces;

namespace StudentManagementApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupController(IGroupService groupService) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllGroups()
        {
            var groups = await groupService.GetAllGroupsAsync();
            return Ok(groups);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetGroupById(int id)
        {
            var group = await groupService.GetByIdAsync(id);
            if (group == null) return NotFound();
            return Ok(group);
        }


        [HttpPost]
        public async Task<IActionResult> CreateGroup(GroupCreateDto groupDto)
        {
            var createdGroup = await groupService.CreateGroupAsync(groupDto);
            return CreatedAtAction(nameof(GetGroupById), new { id = createdGroup.Id }, createdGroup);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGroup(int id)
        {
            var result = await groupService.DeleteGroupAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGroup(int id, GroupUpdateDto groupDto)
        {
            var updatedGroup = await groupService.UpdateGroupAsync(id, groupDto);
            if (updatedGroup == null) return NotFound();
            return Ok(updatedGroup);
        }
    }
}

using EducationalInnovations.Application.Models.Tags;
using EducationalInnovations.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace EducationalInnovations.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TagController : ControllerBase
{
    private readonly ITagService _tagService;

    public TagController(ITagService tagService)
    {
        _tagService = tagService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTag(CreateTagDto dto)
    {
        return Ok(await _tagService.CreateTagAsync(dto));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetTagById(int id)
    {
        return Ok(await _tagService.GetTagByIdAsync(id));
    }


    [HttpGet]
    public async Task<IActionResult> GetAllTags()
    {
        return Ok(await _tagService.GetAllTagsAsync());
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTag(int id, UpdateTagDto dto)
    {
        return Ok(await _tagService.UpdateTagAsync(id, dto));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTag(int id)
    {
        return Ok(await _tagService.DeleteTagAsync(id));
    }
}

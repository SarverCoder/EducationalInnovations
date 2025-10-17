using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Tags;

namespace EducationalInnovations.Application.Services;

public interface ITagService
{
    Task<ApiResult<string>> CreateTagAsync(CreateTagDto dto);
    Task<TagDto> GetTagByIdAsync(int id);
    Task<List<TagDto>> GetAllTagsAsync();
    Task<ApiResult<string>> UpdateTagAsync(int id, UpdateTagDto dto);
    Task<ApiResult<string>> DeleteTagAsync(int id);
}
using AutoMapper;
using EducationalInnovations.Application.Models;
using EducationalInnovations.Application.Models.Tags;
using EducationalInnovations.Domain.Entities;
using EducationalInnovations.Domain.Exceptions;
using EducationalInnovations.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EducationalInnovations.Application.Services.Implementations;

public class TagService : ITagService
{
    private readonly DatabaseContext _context;
    private readonly IMapper _mapper;


    public TagService(DatabaseContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<ApiResult<string>> CreateTagAsync(CreateTagDto dto)
    {
        var tag = _mapper.Map<Tag>(dto);

        await _context.Tags.AddAsync(tag);
        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Tag successfully created");
    }

    public async Task<TagDto> GetTagByIdAsync(int id)
    {
        var tag = await _context.Tags.FirstOrDefaultAsync(x => x.Id == id);

        if (tag == null)
        {
            throw new NotFoundException("Tag not found");
        }

        return _mapper.Map<TagDto>(tag);

    }

    public async Task<List<TagDto>> GetAllTagsAsync()
    {
        var tags = await _context.Tags.ToListAsync();

        var result = _mapper.Map<List<TagDto>>(tags);

        return result;
    }

    public async Task<ApiResult<string>> UpdateTagAsync(int id, UpdateTagDto dto)
    {
        var tag = await _context.Tags.FirstOrDefaultAsync(x => x.Id == id);

        if (tag is null)
        {
            throw new NotFoundException("Tag not found");
        }

        _mapper.Map(dto, tag);

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Tag successfully updated");
    }

    public async Task<ApiResult<string>> DeleteTagAsync(int id)
    {
        var tag = await _context.Tags.FirstOrDefaultAsync(x => x.Id == id);

        if (tag is null)
        {
            throw new NotFoundException("Tag not found");
        }

        _context.Tags.Remove(tag);

        await _context.SaveChangesAsync();

        return ApiResult<string>.Success("Tag successfully deleted");
    }
}
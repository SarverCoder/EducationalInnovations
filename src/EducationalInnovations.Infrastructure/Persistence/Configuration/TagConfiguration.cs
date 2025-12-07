using EducationalInnovations.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EducationalInnovations.Infrastructure.Persistence.Configuration;

public class TagConfiguration : IEntityTypeConfiguration<Tag>
{
    public void Configure(EntityTypeBuilder<Tag> builder)
    {
        builder.HasData(
            new Tag { Id = 1, Name = "Innovation", Description = "Innovatsiyalar haqida" },
            new Tag { Id = 2, Name = "Technology", Description = "Texnologiyalar" },
            new Tag { Id = 3, Name = "Education", Description = "Ta'lim mavzulari" },
            new Tag { Id = 4, Name = "AI", Description = "Sun'iy intellekt" },
            new Tag { Id = 5, Name = "Machine Learning", Description = "ML mavzulari" },
            new Tag { Id = 6, Name = "Psychology", Description = "Psixologiya" },
            new Tag { Id = 7, Name = "Motivation", Description = "Motivatsiya" },
            new Tag { Id = 8, Name = "Research", Description = "Tadqiqotlar" },
            new Tag { Id = 9, Name = "Science", Description = "Fan yangiliklari" },
            new Tag { Id = 10, Name = "Lifestyle", Description = "Turmush tarzi" }
        );

    }
}
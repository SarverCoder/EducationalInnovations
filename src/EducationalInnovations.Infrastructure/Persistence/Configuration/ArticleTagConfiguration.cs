using EducationalInnovations.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EducationalInnovations.Infrastructure.Persistence.Configuration;

public class ArticleTagConfiguration : IEntityTypeConfiguration<ArticleTag>
{
    public void Configure(EntityTypeBuilder<ArticleTag> builder)
    {
        builder.HasData(
            // Article 1
            new ArticleTag {Id = 1, ArticleId = 1, TagId = 1 },
            new ArticleTag {Id = 2, ArticleId = 1, TagId = 4 },
            new ArticleTag {Id = 3, ArticleId = 1, TagId = 3 },

            // Article 2
            new ArticleTag {Id = 4, ArticleId = 2, TagId = 5 },
            new ArticleTag {Id = 5, ArticleId = 2, TagId = 9 },

            // Article 3
            new ArticleTag {Id = 6, ArticleId = 3, TagId = 6 },
            new ArticleTag {Id = 7, ArticleId = 3, TagId = 7 },

            // Article 4
            new ArticleTag {Id = 8, ArticleId = 4, TagId = 1 },
            new ArticleTag {Id = 9, ArticleId = 4, TagId = 3 },

            // Article 5
            new ArticleTag { Id = 10, ArticleId = 5, TagId = 10 },
            new ArticleTag { Id = 11, ArticleId = 5, TagId = 7 },

            // Article 6
            new ArticleTag { Id = 12, ArticleId = 6, TagId = 9 },
            new ArticleTag { Id = 13, ArticleId = 6, TagId = 8 },

            // Article 7
            new ArticleTag { Id = 14, ArticleId = 7, TagId = 4 },
            new ArticleTag { Id = 15, ArticleId = 7, TagId = 5 },

            // Article 8
            new ArticleTag { Id = 16, ArticleId = 8, TagId = 2 },
            new ArticleTag { Id = 17, ArticleId = 8, TagId = 3 },

            // Article 9
            new ArticleTag { Id = 18, ArticleId = 9, TagId = 4 },
            new ArticleTag { Id = 19, ArticleId = 9, TagId = 1 },

            // Article 10
            new ArticleTag { Id = 20, ArticleId = 10, TagId = 8 },
            new ArticleTag { Id = 21, ArticleId = 10, TagId = 9 }
        );

    }
}
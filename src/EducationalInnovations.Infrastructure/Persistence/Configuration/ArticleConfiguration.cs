using EducationalInnovations.Domain.Entities;
using EducationalInnovations.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Reflection.Emit;

namespace EducationalInnovations.Infrastructure.Persistence.Configuration;

public class ArticleConfiguration : IEntityTypeConfiguration<Article>
{
    public void Configure(EntityTypeBuilder<Article> builder)
    {

        var seedDate = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        builder.HasData(
            new Article { Id = 1, Title = "AI ta'lim sohasida yangiliklar", Summary = "AI asosida ta'limdagi o'zgarishlar", Content = "To'liq kontent", Category = ArticleCategory.PedagogicalInnovation, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate },
            new Article { Id = 2, Title = "Machine Learning nima?", Summary = "Oddiy tushuntirish", Content = "To'liq matn", Category = ArticleCategory.MethodologicalInnovation, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate },
            new Article { Id = 3, Title = "Motivatsiya psixologiyasi", Summary = "Motivatsiya qanday ishlaydi", Content = "Matn", Category = ArticleCategory.Research, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate },
            new Article { Id = 4, Title = "Innovatsion ta'lim yondashuvlari", Summary = "Ta'limdagi zamonaviy usullar", Content = "Matn", Category = ArticleCategory.TechnologicalInnovation, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate },
            new Article { Id = 5, Title = "Lifestyle va samarali o'qish", Summary = "O'qish va hayot balansi", Content = "Matn", Category = ArticleCategory.CaseStudy, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate },
            new Article { Id = 6, Title = "Fan olamidagi yangiliklar", Summary = "2025 ilmiy yangiliklari", Content = "Matn", Category = ArticleCategory.MethodologicalInnovation, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate },
            new Article { Id = 7, Title = "AI va Machine Learning farqi", Summary = "Qisqa tushuncha", Content = "Matn", Category = ArticleCategory.Research, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate },
            new Article { Id = 8, Title = "Texnologiyaning ta'limga ta'siri", Summary = "Ta'lim va texnologiya", Content = "Matn", Category = ArticleCategory.MethodologicalInnovation, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate },
            new Article { Id = 9, Title = "O'qituvchilar uchun AI qo'llanmalar", Summary = "AI yordamida dars berish", Content = "Matn", Category = ArticleCategory.CaseStudy, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate },
            new Article { Id = 10, Title = "Yangi ilmiy tadqiqotlar", Summary = "2025 yil uchun topilmalar", Content = "Matn", Category = ArticleCategory.Research, Status = ArticleStatus.Published, AuthorId = 1, PublishedAt = seedDate }
            );

    }
}
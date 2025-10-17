using EducationalInnovations.WebApi.Middlewares;

namespace EducationalInnovations.WebApi.Extensions;

public static class AppExtensions
{
    public static void GlobalException(this IApplicationBuilder app)
    {
        app.UseMiddleware<GlobalExceptionMiddleware>();
    }

    public static void CrossOrigin(this IApplicationBuilder app)
    {
        app.UseCors("AllowSpecificOrigin");
    }

}
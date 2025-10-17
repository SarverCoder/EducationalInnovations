using EducationalInnovations.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System.Security.Cryptography;
using System.Text;
using EducationalInnovations.Domain.Enums;

namespace EducationalInnovations.Infrastructure.Persistence.Configuration;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.HasData(GetSeedUser());
    }

    private static string Encrypt(string password, string salt)
    {
        using var algorithm = new Rfc2898DeriveBytes(
            password: password,
            salt: Encoding.UTF8.GetBytes(salt),
            iterations: 10000,
            hashAlgorithm: HashAlgorithmName.SHA256);

        return Convert.ToBase64String(algorithm.GetBytes(32));
    }

    private static User GetSeedUser()
    {
        const string seedSalt = "9f7d6dc5-34b4-4b66-a65e-0dc2fc17c0db";
        const string seedPassword = "Admin@123";

        return new User()
        {
            Id = -1,
            FirstName = "Adminjon",
            LastName = "Adminov",
            Email = "Admin@gmail.com",
            PhoneNumber = "+999999999",
            Role = UserRole.Admin,
            PasswordSalt = seedSalt,
            PasswordHash = Encrypt(seedPassword, seedSalt)
        };


    }
}
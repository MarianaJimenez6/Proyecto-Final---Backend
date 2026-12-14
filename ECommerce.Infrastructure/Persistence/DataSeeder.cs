using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;

namespace ECommerce.Infrastructure.Persistence;

public static class DataSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        IPasswordHasher hasher,
        IConfiguration configuration,
        CancellationToken cancellationToken = default)
    {
        if (!await context.Products.AnyAsync(cancellationToken))
        {
            var categoryId = Guid.Parse("11111111-1111-1111-1111-111111111111");
            context.Products.AddRange(
                new Product("Laptop Dell", "Laptop gaming i7", 1200.99m, 15, categoryId),
                new Product("Iphone 15", "Celular Apple", 899.99m, 8, categoryId),
                new Product("Casco Moto", "Casco integral", 85.50m, 25, categoryId));
            await context.SaveChangesAsync(cancellationToken);
        }

        var email = configuration["SeedAdmin:Email"]
            ?? throw new InvalidOperationException("Falta configurar SeedAdmin:Email.");
        var password = configuration["SeedAdmin:Password"]
            ?? throw new InvalidOperationException("Falta configurar SeedAdmin:Password.");
        var name = configuration["SeedAdmin:Name"] ?? "Admin";

        if (await context.Users.AnyAsync(u => u.Email == email, cancellationToken))
            return;

        context.Users.Add(new User(name, email, hasher.Hash(password), "Admin"));
        await context.SaveChangesAsync(cancellationToken);
    }
}

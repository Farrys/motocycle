using MotoVektor.Models;

namespace MotoVektor.Data;

public static class SeedData
{
    public static void Initialize(ApplicationDbContext db)
    {
        if (!db.Users.Any())
        {
            db.Users.Add(new UserAccount
            {
                FullName = "Тестовый пользователь",
                Email = "demo@motovektor.ru",
                PasswordHash = "demo_password_hash",
                Phone = "+7 (900) 000-00-00"
            });
        }

        db.SaveChanges();
    }
}

using MotoVektor.Data;
using MotoVektor.Models;

namespace MotoVektor.Services;

public class AuthService
{
    private readonly ApplicationDbContext _db;

    public AuthService(ApplicationDbContext db)
    {
        _db = db;
    }

    public bool Register(RegisterViewModel model)
    {
        if (_db.Users.Any(x => x.Email == model.Email))
        {
            return false;
        }

        _db.Users.Add(new UserAccount
        {
            FullName = model.FullName,
            Email = model.Email,
            PasswordHash = $"hash::{model.Password}",
            Phone = model.Phone
        });

        _db.SaveChanges();
        return true;
    }

    public bool Login(LoginViewModel model)
    {
        return _db.Users.Any(x => x.Email == model.Email && x.PasswordHash == $"hash::{model.Password}");
    }
}

using SocialNetwork.Service.Interface;

namespace SocialNetwork.Service;

public class BCryptPasswordHasher : IPasswordHasher
{
    public string HashPassword(string password) => BCrypt.Net.BCrypt.HashPassword(password, workFactor: 11);
    public bool VerifyHashedPassword(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
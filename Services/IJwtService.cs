using BookBooks.Models;

namespace BookBooks.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
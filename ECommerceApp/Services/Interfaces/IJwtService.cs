namespace ECommerceApp.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(
                int customerId,
                string email,
                IEnumerable<string> roles
            );
    }
}

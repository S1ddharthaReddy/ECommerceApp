namespace ECommerceApp.DTOs.CustomerDTOs
{
    public class LoginResponseDTO
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string Message { get; set; }

        public string AccessToken { get; set; }

        public string TokenType { get; set; }

        public List<string> Roles { get; set; }
    }
}

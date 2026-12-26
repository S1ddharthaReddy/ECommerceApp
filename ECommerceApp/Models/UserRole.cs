namespace ECommerceApp.Models
{
    public class UserRole
    {
        public int CustomerId { get; set; }

        public Customer Customer { get; set; }

        public int RoleId { get; set; }

        public Role Role { get; set; }
    }
}

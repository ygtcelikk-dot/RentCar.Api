namespace RentCar.Core.DTOs
{
    public class CreateUserDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
    }
    public class UpdateUserDto : CreateUserDto
    {
        public int Id { get; set; }
    }
}
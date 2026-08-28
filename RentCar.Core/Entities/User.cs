using System;
using System.Collections.Generic;
using System.Text;

namespace RentCar.Core.Entities
{
    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        public Role? Role { get; set; }
    }
}

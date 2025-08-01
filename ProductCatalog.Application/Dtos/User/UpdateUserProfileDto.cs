using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Dtos.Users
{
    public class UpdateUserProfileDto
    {
        public string? FirstName { get; set; } // null ise güncellenmez
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; } // null ise güncellenmez
        public string? Address { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductCatalog.Application.Dtos.Users;

namespace ProductCatalog.Application.Abstracts.Services
{
    public interface IUserService
    {
        Task<UserDto> GetByIdAsync(int userId);
        Task UpdateProfileAsync(int userId, UpdateUserProfileDto dto);
    }
}


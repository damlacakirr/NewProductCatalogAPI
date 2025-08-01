using ProductCatalog.Application.Abstracts.Repositories;
using ProductCatalog.Application.Abstracts.Services;
using ProductCatalog.Application.Dtos.Users;
using ProductCatalog.Domain.Entities;

namespace ProductCatalog.Infrastructure.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<UserDto> GetByIdAsync(int userId)
        {
            var user = await _repository.GetByIdAsync(userId)
                       ?? throw new Exception("Kullanıcı bulunamadı");

            return new UserDto
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Address = user.Address
            };
        }

        public async Task UpdateProfileAsync(int userId, UpdateUserProfileDto dto)
        {
            var user = await _repository.GetByIdAsync(userId)
                       ?? throw new Exception("Kullanıcı bulunamadı");
            //  E-posta değiştiriliyorsa, çakışma kontrolü,kullanıcı aynı e mail adresini girebilir
            if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != user.Email)
            {
                var existingUser = await _repository.GetByEmailAsync(dto.Email);
                if (existingUser != null)
                    throw new Exception("Bu email başka bir kullanıcıya ait.");

                //user.Email = dto.Email; gereksiz 
            }

            if (!string.IsNullOrWhiteSpace(dto.FirstName))
                user.FirstName = dto.FirstName;

            if (!string.IsNullOrWhiteSpace(dto.LastName))
                user.LastName = dto.LastName;

            if (!string.IsNullOrWhiteSpace(dto.Email))
                user.Email = dto.Email;

            if (!string.IsNullOrWhiteSpace(dto.Address))
                user.Address = dto.Address;
            //aynı şifreyi tekrar hash yapmasın diye ekledim
            if (!string.IsNullOrWhiteSpace(dto.Password) &&!BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }


            await _repository.UpdateAsync(user);
        }
    }
}

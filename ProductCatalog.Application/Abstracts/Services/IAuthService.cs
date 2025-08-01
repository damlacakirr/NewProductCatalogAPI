using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductCatalog.Application.Abstracts.Services
{
    public interface IAuthService
    {
        Task<string> RegisterAsync(string firstName, string lastName, string email, string password, string role = "User");
        Task<string> LoginAsync(string email, string password);
    }
}
//Yeni kullanıcı kaydedilir
//Kullanıcı giriş yaparsa ona JWT token döner.

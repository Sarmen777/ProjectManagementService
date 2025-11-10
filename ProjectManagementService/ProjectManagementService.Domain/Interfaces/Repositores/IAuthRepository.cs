using Microsoft.AspNetCore.Identity;
using ProjectManagementService.Domain.DomainModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagementService.Domain.Interfaces.Repositores
{
    public interface IAuthRepository
    {
        Task<IdentityResult> RegisterUserAsync(User user, string password);
        Task<User> GetUserByNameAsync(string userName);
        Task<bool> CheckPasswordAsync(User user, string password);
    }
}

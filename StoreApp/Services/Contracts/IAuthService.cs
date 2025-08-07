using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using StoreApp.Entities.Dtos;

namespace StoreApp.Services.Contracts
{
    public interface IAuthService
    {
        IEnumerable<IdentityRole> Roles { get;}
        IEnumerable<IdentityUser> GetAllUsers();

        Task<IdentityResult> CreateUser(UserDtoForCreation userDtoForCreation);
        Task<UserDtoForUpdate> GetOneUserForUpdate(string userName);
        Task<IdentityUser> GetOneUser(string userName);
        Task Update(UserDtoForUpdate userDto);
        Task<IdentityResult> ResetPassword(ResetPasswordDto model);
        Task<IdentityResult> DeleteOneUser(string userName);

    }
}

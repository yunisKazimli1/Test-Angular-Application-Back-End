using AngularTestProjectApi.Application.Models;
using AngularTestProjectApi.Domain.Entities;

namespace AngularTestProjectApi.Application.Interfaces
{
    public interface IRegistration
    {
        public Task<List<BranchDTO>> GetBranchesAsync();
        public Task<bool> CheckIfUsernameUniqueAsync(string username);
        public Task RegisterNewUser(RegistrationDTO registrationDTO);
        public Task<Branch> GetBranchByIdAsync(int id);
        public Task<string> GetHashOfPasswordAsync(string password);
    }
}

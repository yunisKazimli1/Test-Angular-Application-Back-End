using AngularTestProjectApi.Application.Interfaces;
using AngularTestProjectApi.Application.Models;
using AngularTestProjectApi.Domain.Entities;
using AngularTestProjectApi.Infrastructure.Context;
using AutoMapper;

namespace AngularTestProjectApi.Infrastructure.Repositories
{
    public class Registration : IRegistration
    {
        private readonly IMapper mapper;
        private readonly RegistrationContext context;
        public Registration(IMapper _mapper, RegistrationContext context)
        {
            mapper = _mapper;
            this.context = context;
        }

        public async Task<bool> CheckIfUsernameUniqueAsync(string username)
        {
            User user = context.Users.FirstOrDefault(el => el.UserName == username.Trim());

            return user == null;
        }

        public async Task<Branch> GetBranchByIdAsync(int id)
        {
            Branch branch = context.Branches.FirstOrDefault(el => el.Id == id);

            if (branch == null) throw new Exception("Brach not found");

            return branch;
        }

        public async Task<List<BranchDTO>> GetBranchesAsync()
        {
            List<Branch> branches = context.Branches.ToList();

            List<BranchDTO> mappedBranches = branches.Select(el => mapper.Map<BranchDTO>(el)).ToList();

            if (mappedBranches == null || mappedBranches.Count == 0) throw new Exception("Branches not found");

            return mappedBranches;
        }

        public async Task<string> GetHashOfPasswordAsync(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public async Task RegisterNewUser(RegistrationDTO registrationDTO)
        {
            User newUser = mapper.Map<User>(registrationDTO);

            newUser.Branch = await GetBranchByIdAsync(registrationDTO.BranchId);
            newUser.Password = await GetHashOfPasswordAsync(registrationDTO.Password);

            context.Users.Add(newUser);

            context.SaveChanges();
        }
    }
}

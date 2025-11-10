using AngularTestProjectApi.Domain.Entities;

namespace AngularTestProjectApi.Application.Models
{
    public class RegistrationDTO
    {
        public string CompanyName { get; set; }
        public int BranchId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
    }
}

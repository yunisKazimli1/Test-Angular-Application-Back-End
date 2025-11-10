using AngularTestProjectApi.Domain.Entities;
using AngularTestProjectApi.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AngularTestProjectApi.Infrastructure.Context
{
    public class RegistrationContext : DbContext
    {
        public RegistrationContext(DbContextOptions<RegistrationContext> options) : base(options) { }

        public DbSet<Branch> Branches { get; set; }
        public DbSet<User> Users { get; set; }
    }
}

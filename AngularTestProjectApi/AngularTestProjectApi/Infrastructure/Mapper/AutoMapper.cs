using AngularTestProjectApi.Application.Interfaces;
using AngularTestProjectApi.Application.Models;
using AngularTestProjectApi.Domain.Entities;
using AutoMapper;

namespace AngularTestProjectApi.Infrastructure.Mapper
{
    public class AutoMapper : Profile
    {
        public AutoMapper() 
        {
            CreateMap<Branch, BranchDTO>();
            CreateMap<RegistrationDTO, User>();
        }
    }
}

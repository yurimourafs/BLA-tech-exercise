using AutoMapper;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Application.Features.Users.DTOs;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<UserTask, UserTaskDto>();
        CreateMap<CreateUserTaskDto, UserTask>();
        CreateMap<UpdateUserTaskDto, UserTask>();
        CreateMap<UserDto, User>();
    }
}
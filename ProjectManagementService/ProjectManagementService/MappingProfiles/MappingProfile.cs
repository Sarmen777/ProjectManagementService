using AutoMapper;
using ProjectManagementService.Domain.DomainModels;
using ProjectManagementService.Shared.DTO_s.Project.DTO_s;
using ProjectManagementService.Shared.DTO_s.ProjectMember.DTO_s;
using ProjectManagementService.Shared.DTO_s.Task.DTO_s;
using ProjectManagementService.Shared.DTO_s.User.DTO_s;

namespace ProjectManagementService.PL.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserResponseDto>().ReverseMap();
            CreateMap<UserUpdateDto, User>().ReverseMap();

            CreateMap<ProjectCreateDto, Project>().ReverseMap();
            CreateMap<ProjectUpdateDto, Project>().ReverseMap();
            CreateMap<Project, ProjectResponseDto>().ReverseMap();

            CreateMap<TaskCreateDto, TaskItem>().ReverseMap();
            CreateMap<TaskUpdateDto, TaskItem>().ReverseMap();
            CreateMap<TaskItem, TaskResponseDto>()
                .ForMember(dest => dest.AssignedUserName,
                    opt => opt.MapFrom(src => src.AssignedUser != null ? src.AssignedUser.UserName : null))
                .ReverseMap();

            CreateMap<ProjectMemberCreateDto, ProjectMember>().ReverseMap();
            CreateMap<ProjectMemberUpdateDto, ProjectMember>().ReverseMap();
            CreateMap<ProjectMember, ProjectMemberResponseDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.User.Email))
                .ForMember(dest => dest.Role, opt => opt.MapFrom(src => src.Role.ToString()))
                .ReverseMap();
        }
    }
}

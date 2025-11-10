using AuditLogService.Domain;
using AuditLogService.Shared.Dtos;
using AutoMapper;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AuditLogService.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AuditLogCreateDto, AuditLog>().ReverseMap();
            CreateMap<AuditLog, AuditLogResponseDto>().ReverseMap();
        }
    }
}

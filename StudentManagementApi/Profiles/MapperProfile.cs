using AutoMapper;
using StudentManagementApi.Dtos;
using StudentManagementApi.Dtos.GroupDtos;
using StudentManagementApi.Models;

namespace StudentManagementApi.Profiles
{
    public class MapperProfile: Profile
    {
      public MapperProfile() 
        {
            CreateMap<StudentCreateDto, Student>();
            CreateMap<StudentUpdateDto, Student>();
            CreateMap<Student, StudentGetDto>()
           .ForMember(dest => dest.GroupName, opt => opt.MapFrom(src => src.Group.Name)); 
            CreateMap<Group, GroupInStudentGetDto>();
            CreateMap<GroupCreateDto, Group>();
            CreateMap<GroupUpdateDto, Group>();
            CreateMap<Group, GroupGetDto>();
        }
    }
}

using AutoMapper;
using BLL.DTOs.User;
using DAL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Mapping.UserMapping.OutcomingData
{
    public class PendingUsersProfile : Profile
    {
        public PendingUsersProfile()
        {
            CreateMap<ApplicationUser, PendingUsersDto>()
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.AccountStatus.ToString()))
                .ForMember(dest => dest.EducationLevel, opt => opt.MapFrom(src => src.EducationalLevel.EducationalLevelName));
        }
    }
}

using AutoMapper;
using BLL.DTOs;
using DAL.Model;
using DAL.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Mapping.UserMapping.IncomingData
{
    public class RegisterProfile : Profile
    {
        public RegisterProfile()
        {
            CreateMap<RegisterDto, ApplicationUser>()
                .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));        }
    }
}

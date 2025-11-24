using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using Domain.DTOs;
using Domain.Entities;

namespace Application.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Note,NoteDTOs>().ReverseMap();
            CreateMap<NoteDTOs,Note>();
            CreateMap<Note,NoteDTOs>();
        }}
}

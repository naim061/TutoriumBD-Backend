using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TutoriumBD.Core.DTOs.Tutors;
using TutoriumBD.Core.Entities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TutoriumBD.Mappings.Profiles.TutorProfileMapping
{
    public class TutorProfileMapping : Profile
    {
        public TutorProfileMapping()
        {
            // Mapping from Entity to DTO
            CreateMap<TutorProfile, TutorDto>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name)) // Assuming User navigation property
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePicturePath))
                .ForMember(dest => dest.NIDPictureUrl, opt => opt.MapFrom(src => src.NIDPicturePath))
                .ForMember(dest => dest.UniversityIdCardUrl, opt => opt.MapFrom(src => src.UniversityIdCardPath))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt));

            // Mapping from Create/Update DTOs to Entity
            CreateMap<CreateTutorRequestDto, TutorProfile>()
                .ForMember(dest => dest.ProfilePicturePath, opt => opt.Ignore()) // File handling done separately
                .ForMember(dest => dest.NIDPicturePath, opt => opt.Ignore())
                .ForMember(dest => dest.UniversityIdCardPath, opt => opt.Ignore());

            CreateMap<UpdateTutorRequestDto, TutorProfile>()
                .ForMember(dest => dest.ProfilePicturePath, opt => opt.Ignore())
                .ForMember(dest => dest.NIDPicturePath, opt => opt.Ignore())
                .ForMember(dest => dest.UniversityIdCardPath, opt => opt.Ignore());
        }
    }
}

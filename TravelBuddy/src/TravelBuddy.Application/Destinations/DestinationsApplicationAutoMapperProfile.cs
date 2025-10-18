using AutoMapper;
using TravelBuddy.Destinations;
using TravelBuddy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Destinations
{
    public class DestinationsApplicationAutoMapperProfile : Profile
    {
        public DestinationsApplicationAutoMapperProfile()
        {
            CreateMap<Destination, DestinationDTO>()
                .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => src.Coordinates != null ? src.Coordinates.Latitude : 0))
                .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => src.Coordinates != null ? src.Coordinates.Longitude : 0));
            CreateMap<CreateUpdateDestinationDTO, Destination>()
                .ForMember(dest => dest.Coordinates, opt => opt.MapFrom(src => new Coordinates(src.Latitude, src.Longitude)));
            CreateMap<CreateUpdateCalificationDTO, Calification>();
            CreateMap<Calification, CalificationDTO>();
        }
    }
}

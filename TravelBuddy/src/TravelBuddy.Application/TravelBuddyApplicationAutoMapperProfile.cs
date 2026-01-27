using AutoMapper;
using TravelBuddy.Destinations;

namespace TravelBuddy;

public class TravelBuddyApplicationAutoMapperProfile : Profile
{
    public TravelBuddyApplicationAutoMapperProfile()
    {
        CreateMap<CreateUpdateCalificationDTO, Calification>();
        CreateMap<Calification, CalificationDTO>();
        
        CreateMap<CreateUpdateDestinationDTO, DestinationDTO>();
        CreateMap<Destination, DestinationDTO>();
        
        CreateMap<CreateFavDestinationDTO, FavDestination>();
        CreateMap<FavDestination, FavDestinationDTO>()
            .ForMember(
                dest => dest.Destination,
                opt => opt.MapFrom(src => new DestinationDTO
                {
                    Id = src.DestinationId
                })
            );

    }
}

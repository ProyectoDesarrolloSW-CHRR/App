using AutoMapper;
using TravelBuddy.Destinations;

namespace TravelBuddy;

public class TravelBuddyApplicationAutoMapperProfile : Profile
{
    public TravelBuddyApplicationAutoMapperProfile()
    {
        CreateMap<CreateFavDestinationDTO, FavDestination>();
        CreateMap<FavDestination, FavDestinationDTO>()
            .ForMember(
                dest => dest.Destination,
                opt => opt.MapFrom(src => new DestinationDTO
                {
                    Id = src.DestinationId
                })
            );

        CreateMap<CreateUpdateDestinationDTO, DestinationDTO>();
        CreateMap<Destination, DestinationDTO>();
    }
}

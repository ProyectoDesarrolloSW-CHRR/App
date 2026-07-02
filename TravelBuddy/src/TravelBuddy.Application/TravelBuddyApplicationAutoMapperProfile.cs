using AutoMapper;
using TravelBuddy.Destinations;
using TravelBuddy.Notifications;
using TravelBuddy.Metricas;
using TravelBuddy.TravelExperiences;

namespace TravelBuddy;

public class TravelBuddyApplicationAutoMapperProfile : Profile
{
    public TravelBuddyApplicationAutoMapperProfile()
    {
        CreateMap<Destination, DestinationDTO>()
                .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => src.Coordinates != null ? src.Coordinates.Latitude : 0))
                .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => src.Coordinates != null ? src.Coordinates.Longitude : 0));
        CreateMap<CreateUpdateDestinationDTO, Destination>()
            .ForMember(dest => dest.Coordinates, opt => opt.MapFrom(src => new Coordinates(src.Latitude, src.Longitude)));
        CreateMap<CreateUpdateCalificationDTO, Calification>();
        CreateMap<Calification, CalificationDTO>();

        CreateMap<CreateFavDestinationDTO, FavDestination>();
        CreateMap<FavDestination, FavDestinationDTO>()
            .ForMember(
                dest => dest.Destination,
                opt => opt.MapFrom(src => new DestinationDTO
                {
                    Id = src.DestinationId
                })
            );

        CreateMap<TravelExperience, TravelExperienceDTO>().ForMember(d => d.AppreciationText, o => o.MapFrom(s => s.Appreciation.ToString())); ;
        CreateMap<TravelExperienceImage, TravelExperienceImageDTO>();
        
        CreateMap<KeyWord, KeyWordDTO>();

        CreateMap<CreateUpdateTravelExperienceDTO, TravelExperience>()
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.KeyWords, opt => opt.Ignore());

        CreateMap<CreateDestinationApiSearchMetricaDTO, DestinationApiSearchMetrica>();

        CreateMap<Notification, NotificationDTO>();
        CreateMap<NotificationUser, NotificationUserDTO>();

        CreateMap<CreateUpdateNotificationDTO, Notification>()
            .ForMember(n => n.NotificationUsers, opt => opt.Ignore());
    }
}

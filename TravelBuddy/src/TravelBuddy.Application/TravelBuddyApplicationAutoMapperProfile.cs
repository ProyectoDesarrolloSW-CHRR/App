using AutoMapper;
using TravelBuddy.Destinations;
using TravelBuddy.Notifications;
using TravelBuddy.Metricas;
using TravelBuddy.TravelExperiences;
using System;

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

        CreateMap<TravelExperience, TravelExperienceDTO>();
        CreateMap<TravelExperienceImage, TravelExperienceImageDTO>();
        
        CreateMap<KeyWord, KeyWordDTO>();

        CreateMap<CreateUpdateTravelExperienceDTO, TravelExperience>()
            .ForMember(dest => dest.Images, opt => opt.Ignore())
            .ForMember(dest => dest.UserId, opt => opt.Ignore())
            .ForMember(dest => dest.KeyWords, opt => opt.Ignore());

        CreateMap<CreateDestinationApiSearchMetricaDTO, DestinationApiSearchMetrica>()
            .ForMember( c => c.SearchCityRequestId, opt => opt.Ignore());
        CreateMap<SearchCitiesRequestDTO, SearchCityRequest>();
        CreateMap<SearchCityRequest, SearchCitiesRequestDTO>();
        CreateMap<SearchCityRequest, SearchCitiesMetricaResponseDTO>()
            .ForMember(s => s.ResponseTimeMs, opt => opt.Ignore())
            .ForMember(s => s.IsSuccess, opt => opt.Ignore());
        CreateMap<SearchCitiesRequestDTO, SearchCitiesMetricaResponseDTO>()
            .ForMember(s => s.ResponseTimeMs, opt => opt.Ignore());

        CreateMap<CreateEventApiSearchMetricaDTO, EventsApiSearchMetrica>()
             .ForMember(c => c.SearchEventRequestId, opt => opt.Ignore());
        CreateMap<SearchEventsRequestDTO, SearchEventRequest>();
        CreateMap<SearchEventRequest, SearchEventsRequestDTO>();
        CreateMap<SearchEventRequest, SearchEventsMetricaResponseDTO>()
            .ForMember(s => s.ResponseTimeMs, opt => opt.Ignore())
            .ForMember(s => s.IsSuccess, opt => opt.Ignore());
        CreateMap<SearchEventsRequestDTO, SearchEventsMetricaResponseDTO>()
            .ForMember(s => s.ResponseTimeMs, opt => opt.Ignore());

        CreateMap<Notification, NotificationDTO>();
        CreateMap<NotificationUser, NotificationUserDTO>();
        CreateMap<Notification, NotificationResponseDTO>()
            .ForMember(nr => nr.NotificationId, opt => opt.MapFrom(n => n.Id))
            .ForMember(nr => nr.IsRead, opt => opt.Ignore());

        CreateMap<CreateUpdateNotificationDTO, Notification>()
            .ForMember(n => n.NotificationUsers, opt => opt.Ignore());
    }
}

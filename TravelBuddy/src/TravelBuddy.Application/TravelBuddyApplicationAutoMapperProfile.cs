using AutoMapper;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text.Json;
using TravelBuddy.Califications;
using TravelBuddy.Destinations;
using TravelBuddy.FavoriteDestinations;
using TravelBuddy.Metricas;
using TravelBuddy.Metricas.Cities;
using TravelBuddy.Metricas.Events;
using TravelBuddy.Notifications;
using TravelBuddy.SearchCities;
using TravelBuddy.TravelExperiences;
using TravelBuddy.Utils.Converters;

namespace TravelBuddy;

public class TravelBuddyApplicationAutoMapperProfile : Profile
{
    public TravelBuddyApplicationAutoMapperProfile()
    {
        CreateMap<CityDTO, DestinationDTO>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.Image, opt => opt.Ignore())
            .ForMember(dest => dest.AvgCalification, opt => opt.Ignore())
            .ForMember(dest => dest.CountCalifications, opt => opt.Ignore())
            .ForMember(dest => dest.ApiId, opt => opt.MapFrom(city => city.Id));
        CreateMap<Destination, DestinationDTO>()
                .ForMember(dest => dest.Latitude, opt => opt.MapFrom(src => src.Coordinates != null ? src.Coordinates.Latitude : 0))
                .ForMember(dest => dest.Longitude, opt => opt.MapFrom(src => src.Coordinates != null ? src.Coordinates.Longitude : 0))
                .ForMember(dest => dest.AvgCalification, opt => opt.Ignore())
                .ForMember(dest => dest.CountCalifications, opt => opt.Ignore());
        CreateMap<CreateUpdateDestinationDTO, Destination>()
            .ForMember(dest => dest.Coordinates, opt => opt.MapFrom(src => new Coordinates(src.Latitude, src.Longitude)));
        CreateMap<CreateUpdateCalificationDTO, Calification>();
        CreateMap<Calification, CalificationDTO>();

        CreateMap<CreateFavDestinationDTO, FavDestination>();
        CreateMap<FavDestination, FavDestinationDTO>();
        CreateMap<FavDestination, FavDestinationDetailDTO>()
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

        CreateMap<JsonElement, CountryResponseDTO>()
            .ForMember(c => c.Code, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "code")))
            .ForMember(c => c.Name, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "name")));

        CreateMap<JsonElement, CityDTO>()
            .ForMember(c => c.Id, opt => opt.MapFrom(json => JsonConverterUtils.GetIntProperty(json, "id")))
            .ForMember(c => c.Name, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "name")))
            .ForMember(c => c.Country, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "country")))
            .ForMember(c => c.Type, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "type")))
            .ForMember(c => c.WikiDataId, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "wikiDataId")))
            .ForMember(c => c.City, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "city")))
            .ForMember(c => c.CountryCode, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "countryCode")))
            .ForMember(c => c.Region, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "region")))
            .ForMember(c => c.RegionCode, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "regionCode")))
            .ForMember(c => c.RegionWdId, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "regionWdId")))
            .ForMember(c => c.Population, opt => opt.MapFrom(json => JsonConverterUtils.GetIntProperty(json, "population")))
            .ForMember(c => c.Latitude, opt => opt.MapFrom(json => JsonConverterUtils.GetDecimalProperty(json, "latitude")))
            .ForMember(c => c.Longitude, opt => opt.MapFrom(json => JsonConverterUtils.GetDecimalProperty(json, "longitude")));

        CreateMap<JsonElement, RegionResponseDTO>()
            .ForMember(r => r.IsoCode, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "isoCode")))
            .ForMember(r => r.Name, opt => opt.MapFrom(json => JsonConverterUtils.GetStringProperty(json, "name")));
    }
}

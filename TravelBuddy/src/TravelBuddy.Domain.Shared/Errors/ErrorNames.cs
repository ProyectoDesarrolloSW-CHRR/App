using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelBuddy.Errors
{
    public static class ErrorNames
    {
        public const string AppPrefix = "TravelBuddy";
        public const string UserIsNotOwner = "You have not permission to perform this action";

        //Destinations
        public const string DestinationNotFound = "Destination not found";

        //Califications
        public const string DuplicateCalification = "You cannot rate the same destination more than one time";
        public const string DuplicateCalificationCode = $"{AppPrefix}:DuplicateCalification";

        //SearchCities
        public const string CityNotFound = "City not found";
        public const string CityNotFoundApiCode = "NOT_FOUND";
        public const string CitiesRateLimit = "You have done many querys, wait a second and search again";

        //Api
        public const string ApiError = "Error fetching API";
        public const string ApiCitiesRateLimit = "You have exceeded the rate limit per second for your plan, BASIC, by the API provider";

        //Profiles
        public const string PasswordsDoNotMatch = "Passwords do not match";
        public const string PasswordIncorrect = "Password is incorrect";
        public const string UserNotFound = "User not found";
        public const string ProfilePhotoNotFound = "Profile photo not found";
        public const string FormatNotValid = "Format not valid, only PNG or JPG allowed";
        public const string FormatNotValidCode = $"{AppPrefix}:FormatNotValid";
        public const string LackOfUserParameters = "Name, surname, and email must not be empty to perform this action";
        public const string ProfileFileRequired = "File is required";

        //Travel Experiences
        public const string TravelExperienceImageNotFound = "Image blob not found";
        public const string MaxImagesExceeded = "You cannot upload more than 5 images for a travel experience";
        public const string MaxImagesExceededCode = $"{AppPrefix}:MaxImagesExceeded";
        public const string MaxKeywordsExceeded = "You cannot add more than 5 keywords for a travel experience";
        public const string MaxKeywordsExceededCode = $"{AppPrefix}:MaxKeywordsExceeded";
        public const string TravelExperienceMissedInformation = "You must provide at least a comment or a keyword for your travel experience";
        public const string TravelExperienceMissedInformationCode = $"{AppPrefix}:TravelExperienceMissedInformation";
        public const string TravelExperienceFilesRequired = "At least one file is required";
        public const string TravelExperienceInvalidFiles = "No valid files were provided";

        //Notifications
        public const string NotificationNotFound = "Notification not found";
        public const string EmailSendError = "Error sending email";

        //Favorite Destinations
        public const string DuplicateFavoriteDestination = "You cannot add the same destination to favorites more than one time";
        public const string DuplicateFavoriteDestinationCode = $"{AppPrefix}:DuplicateFavorite";

        //Missing Configuration
        public const string GeoDBApiKeyMissing = "Geo DB Cities API Key is not configured";
        public const string TicketMasterApiKeyMissing = "Ticket Master API Key is not configured";
        public const string WikimediaUserAgentHeadersMissing = "WikiMedia Headers are not configured";
    }
}

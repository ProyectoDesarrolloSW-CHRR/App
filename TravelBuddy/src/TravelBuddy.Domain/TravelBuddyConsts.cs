using Volo.Abp.Identity;

namespace TravelBuddy;

public static class TravelBuddyConsts
{
    public const string DbTablePrefix = "App";
    public const string? DbSchema = null;
    public const string AdminEmailDefaultValue = IdentityDataSeedContributor.AdminEmailDefaultValue;
    public const string AdminPasswordDefaultValue = IdentityDataSeedContributor.AdminPasswordDefaultValue;
    public const string DefaultDestinationImage = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSQY9HaplhtTfzypfV7QSGPrfTJ_5USPtr-_Q&s";
}
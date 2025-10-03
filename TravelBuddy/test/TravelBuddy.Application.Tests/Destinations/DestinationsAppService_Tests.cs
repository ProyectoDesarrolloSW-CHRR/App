using Shouldly;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Modularity;
using Volo.Abp.Validation;
using Xunit;

namespace TravelBuddy.Destinations
{
    public abstract class DestinationsAppService_Tests<TStartupModule> : TravelBuddyApplicationTestBase<TStartupModule>
        where TStartupModule : IAbpModule
    {
        private readonly IDestinationAppService _destinationAppService;

        protected DestinationsAppService_Tests()
        {
            _destinationAppService = GetRequiredService<IDestinationAppService>();
        }

        [Fact]
        public async Task Should_Create_A_Valid_Destination()
        {
            var result = await _destinationAppService.CreateAsync(
                new CreateUpdateDestinationDTO
                {
                    Name = "Gilbert",
                    Country = "Argentina",
                    Population = 963,
                    Image = "https://municipiosycomunas.com.ar/wp-content/uploads/2018/09/GILBERT.jpg",
                    Latitude = 32.53m,
                    Longitude = 58.93m
                }
            );

            result.Id.ShouldNotBe(Guid.Empty);
            result.Name.ShouldBe("Gilbert");
        }

        [Fact]
        public async Task Should_Not_Create_A_Destination_Without_Name()
        {
            var exception = await Assert.ThrowsAsync<AbpValidationException>(async () =>
            {
                await _destinationAppService.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = "",
                        Country = "Argentina",
                        Population = 963,
                        Image = "https://municipiosycomunas.com.ar/wp-content/uploads/2018/09/GILBERT.jpg",
                        Latitude = 32.53m,
                        Longitude = 58.93m
                    }
                );
            });

            exception.ValidationErrors
                .ShouldContain(err => err.MemberNames.Any(mem => mem == "Name"));
        }

        [Fact]
        public async Task Should_Not_Create_A_Destination_With_Latitude_Out_Of_Range()
        {
            var exception = await Assert.ThrowsAsync<AbpValidationException>(async () =>
            {
                await _destinationAppService.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = "Concepcion del Uruguay",
                        Country = "Argentina",
                        Population = 963,
                        Image = "https://municipiosycomunas.com.ar/wp-content/uploads/2018/09/GILBERT.jpg",
                        Latitude = 200.23m,
                        Longitude = 58.93m
                    }
                );
            });

            exception.ValidationErrors
                .ShouldContain(err => err.MemberNames.Any(mem => mem == "Latitude"));
        }

        [Fact]
        public async Task Should_Not_Create_A_Destination_With_Population_Less_Than_Zero()
        {
            var exception = await Assert.ThrowsAsync<AbpValidationException>(async () =>
            {
                await _destinationAppService.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = "Concepcion del Uruguay",
                        Country = "Argentina",
                        Population = -2,
                        Image = "https://municipiosycomunas.com.ar/wp-content/uploads/2018/09/GILBERT.jpg",
                        Latitude = 200.23m,
                        Longitude = 58.93m
                    }
                );
            });

            exception.ValidationErrors
                .ShouldContain(err => err.MemberNames.Any(mem => mem == "Population"));
        }

        [Fact]
        public async Task Should_Not_Create_A_Destination_With_An_Invalid_Url()
        {
            var exception = await Assert.ThrowsAsync<AbpValidationException>(async () =>
            {
                await _destinationAppService.CreateAsync(
                    new CreateUpdateDestinationDTO
                    {
                        Name = "Concepcion del Uruguay",
                        Country = "Argentina",
                        Population = -2,
                        Image = "Image",
                        Latitude = 200.23m,
                        Longitude = 58.93m
                    }
                );
            });

            exception.ValidationErrors
                .ShouldContain(err => err.MemberNames.Any(mem => mem == "Image"));
        }
    }
}

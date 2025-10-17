using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Destinations
{
    public interface IDestinationAppService :
        ICrudAppService<
            DestinationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateDestinationDTO>
    {
        public Task<SearchByNameResponseDTO> searchCitiesAsync(SearchByNameRequestDTO request);
    }
}

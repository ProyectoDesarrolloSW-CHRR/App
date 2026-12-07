using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Califications
{
    public interface ICalificationService :
        ICrudAppService<
            CalificationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateCalificationDTO>
    {
        public Task<PagedResultDto<CalificationDTO>> GetCalificationsByDestinationIdAsync(CalificationsRequestDTO calificationsRequestDTO);
        public Task<PagedResultDto<CalificationDTO>> GetListForUser(PagedAndSortedResultRequestDto input);
        public Task<CalificationAverage> GetCalificationAverageForDestination(Guid destinationId);
    }
}

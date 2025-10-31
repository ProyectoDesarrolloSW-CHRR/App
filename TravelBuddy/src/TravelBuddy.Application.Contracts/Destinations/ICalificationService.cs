using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace TravelBuddy.Destinations
{
    public interface ICalificationService :
        ICrudAppService<
            CalificationDTO,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateCalificationDTO>
    {
        public Task<PagedResultDto<CalificationDTO>> GetListForUser(PagedAndSortedResultRequestDto input);
    }
}

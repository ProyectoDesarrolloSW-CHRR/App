using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace TravelBuddy.Destinations
{
    
    public class CalificationService : CrudAppService<
                Calification,
                CalificationDTO,
                Guid,
                PagedAndSortedResultRequestDto,
                CreateUpdateCalificationDTO>,
            ICalificationService
    {
        public CalificationService(IRepository<Calification, Guid> repository)
            : base(repository)
        {
        }
    }
}

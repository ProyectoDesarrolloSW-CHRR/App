using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.TravelExperiences
{
    public class TravelExperience : AuditedAggregateRoot<Guid>
    {
        public string? Comment { get; set; }
        
        public Guid UserId { get; set; }

        public Guid DestinationId { get; set; }

        public ICollection<TravelExperienceImage> Images { get; set; } = new List<TravelExperienceImage>();

        public void AddImage(TravelExperienceImage imageUrl)
        {
            if (Images.Count == 5) throw new BusinessException("TravelBuddy:MaxImagesExceeded")
                                        .WithData("message", "You cannot add more than 5 images to your travel experience");

            Images.Add(imageUrl);
        }
    }
}

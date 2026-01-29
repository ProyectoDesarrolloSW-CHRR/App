using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Guids;
using Volo.Abp.Auditing;

namespace TravelBuddy.TravelExperiences
{
    [DisableAuditing]
    public class TravelExperience : AuditedAggregateRoot<Guid>
    {
        private readonly IGuidGenerator _guidGenerator;

        public string? Comment { get; set; }

        public Guid UserId { get; set; }

        public Guid DestinationId { get; set; }

        public ICollection<TravelExperienceImage> Images { get; set; } = new List<TravelExperienceImage>();

        protected TravelExperience() { }

        public TravelExperience(
            Guid id,
            Guid userId,
            Guid destinationId,
            string comment,
            IGuidGenerator guidGenerator
        ) : base(id)
        {
            _guidGenerator = guidGenerator;

            UserId = userId;
            DestinationId = destinationId;
            Comment = comment;

            Images = new List<TravelExperienceImage>();
        }

        public void AddImage(string imageUrl)
        {
            if (Images.Count == 5) throw new BusinessException("TravelBuddy:MaxImagesExceeded")
                                        .WithData("message", "You cannot add more than 5 images to your travel experience");

            Images.Add(
            new TravelExperienceImage(
                _guidGenerator.Create(),
                Id,
                imageUrl
            )
        );
        }
    }
}

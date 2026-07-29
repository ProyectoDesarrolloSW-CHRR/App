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
    public class TravelExperience : AuditedAggregateRoot<Guid>
    {
        public string? Comment { get; set; }

        public Guid UserId { get; set; }

        public Guid DestinationId { get; set; }

        public ICollection<TravelExperienceImage> Images { get; set; } = new List<TravelExperienceImage>();

        public ICollection<KeyWord> KeyWords { get; set; } = new List<KeyWord>();

        public Appreciation Appreciation { get; set; }
        protected TravelExperience() { }

        public TravelExperience(
            Guid id,
            Guid userId,
            Guid destinationId,
            string comment,
            Appreciation appreciation
        ) : base(id)
        {
            UserId = userId;
            DestinationId = destinationId;
            Comment = comment;
            Appreciation = appreciation;

            Images = new List<TravelExperienceImage>();
            KeyWords = new List<KeyWord>();
        }

        public void AddImage (Guid idImage, string imageUrl)
        {
            if (Images.Count == 5) throw new BusinessException("TravelBuddy:MaxImagesExceeded")
                                        .WithData("message", "You cannot add more than 5 images to your travel experience");

            Images.Add(
                new TravelExperienceImage(
                    idImage,
                    Id,
                    imageUrl
                )
            );
        }

        public void ClearImages()
        {
            Images.Clear();
        }

        public void AddKeyWord(Guid idKeyword, string keyWord)
        {
            if (KeyWords.Count == 5) throw new BusinessException("TravelBuddy:MaxKeywordsExceeded")
                                        .WithData("message", "You cannot add more than 5 keywords to your travel experience");

            KeyWords.Add(
                new KeyWord (
                    idKeyword,
                    Id,
                    keyWord.Normalize()
                )
            );
        }
        public void ClearKeyWords()
        {
            KeyWords.Clear();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.Domain.Entities.Auditing;

namespace TravelBuddy.TravelExperiences
{
    public class KeyWord : AuditedEntity<Guid>
    {
        public Guid TravelExperienceId { get; set; }
        public string word { get; set; }

        protected KeyWord() { }

        internal KeyWord(Guid id, Guid travelExperienceId, string keyWord)
            : base(id)
        {
            TravelExperienceId = travelExperienceId;
            word = keyWord;
        }
    }
}

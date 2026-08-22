using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Volo.Abp.TextTemplating;
using Volo.Abp.TextTemplating.Scriban;

namespace TravelBuddy.Templates.Emailing
{
    public class TravelBuddyTemplateDefinitionProvider : TemplateDefinitionProvider
    {
        public override void Define(ITemplateDefinitionContext context)
        {
            context.Add(
                new TemplateDefinition("NotificationList")
                    .WithScribanEngine()
                    .WithVirtualFilePath(
                        "/Templates/Emailing/NotificationList.tpl",
                        isInlineLocalized: true
                    )
            );

            context.Add(
                new TemplateDefinition("Notification")
                    .WithScribanEngine()
                    .WithVirtualFilePath(
                        "/Templates/Emailing/Notification.tpl",
                        isInlineLocalized: true
                    )
            );
        }
    }
}

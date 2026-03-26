using System;
namespace HDI.Frameworks.Entity.Dto.BusinessTopic
{
    public class ReceiveBusinessTopicDto
    {
        public string ApiKey { get; set; }  
        public string Title { get; set; }
        public string Content { get; set; }
        public Guid AgreementId { get; set; }
    }
}


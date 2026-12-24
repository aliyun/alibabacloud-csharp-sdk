// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class ContentPlanTopic : TeaModel {
        [NameInMap("ArticleConversationId")]
        [Validation(Required=false)]
        public string ArticleConversationId { get; set; }

        [NameInMap("ArticleId")]
        [Validation(Required=false)]
        public string ArticleId { get; set; }

        [NameInMap("ArticleStatus")]
        [Validation(Required=false)]
        public string ArticleStatus { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>BOTH</para>
        /// </summary>
        [NameInMap("DeliveryMode")]
        [Validation(Required=false)]
        public string DeliveryMode { get; set; }

        [NameInMap("DiagnosisReferences")]
        [Validation(Required=false)]
        public List<string> DiagnosisReferences { get; set; }

        [NameInMap("Direction")]
        [Validation(Required=false)]
        public string Direction { get; set; }

        [NameInMap("FailReason")]
        [Validation(Required=false)]
        public string FailReason { get; set; }

        [NameInMap("NeedsAttention")]
        [Validation(Required=false)]
        public bool? NeedsAttention { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>PLAN</para>
        /// </summary>
        [NameInMap("OriginType")]
        [Validation(Required=false)]
        public string OriginType { get; set; }

        [NameInMap("PlanId")]
        [Validation(Required=false)]
        public string PlanId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>WS20261126000000000002</para>
        /// </summary>
        [NameInMap("PlannedWebsiteId")]
        [Validation(Required=false)]
        public string PlannedWebsiteId { get; set; }

        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        [NameInMap("Rationale")]
        [Validation(Required=false)]
        public string Rationale { get; set; }

        [NameInMap("RecommendedChannels")]
        [Validation(Required=false)]
        public List<string> RecommendedChannels { get; set; }

        [NameInMap("ScheduledAt")]
        [Validation(Required=false)]
        public string ScheduledAt { get; set; }

        [NameInMap("SkipReason")]
        [Validation(Required=false)]
        public string SkipReason { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>PENDING</para>
        /// </summary>
        [NameInMap("SocialStatus")]
        [Validation(Required=false)]
        public string SocialStatus { get; set; }

        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        [NameInMap("Title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        [NameInMap("TopicId")]
        [Validation(Required=false)]
        public string TopicId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>draft_example001</para>
        /// </summary>
        [NameInMap("WebsiteDraftId")]
        [Validation(Required=false)]
        public string WebsiteDraftId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("WebsiteDraftVersion")]
        [Validation(Required=false)]
        public long? WebsiteDraftVersion { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>WS20261126000000000001</para>
        /// </summary>
        [NameInMap("WebsiteId")]
        [Validation(Required=false)]
        public string WebsiteId { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>SUCCESS</para>
        /// </summary>
        [NameInMap("WebsiteStatus")]
        [Validation(Required=false)]
        public string WebsiteStatus { get; set; }

        [NameInMap("WritingDirection")]
        [Validation(Required=false)]
        public string WritingDirection { get; set; }

    }

}

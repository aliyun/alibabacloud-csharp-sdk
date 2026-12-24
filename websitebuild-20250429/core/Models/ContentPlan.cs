// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class ContentPlan : TeaModel {
        [NameInMap("AdditionalRequirements")]
        [Validation(Required=false)]
        public string AdditionalRequirements { get; set; }

        [NameInMap("AnalysisTaskId")]
        [Validation(Required=false)]
        public string AnalysisTaskId { get; set; }

        [NameInMap("ConfigRevision")]
        [Validation(Required=false)]
        public long? ConfigRevision { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>BOTH</para>
        /// </summary>
        [NameInMap("DeliveryMode")]
        [Validation(Required=false)]
        public string DeliveryMode { get; set; }

        [NameInMap("DiagnosisCompletedAt")]
        [Validation(Required=false)]
        public long? DiagnosisCompletedAt { get; set; }

        [NameInMap("DiagnosisTaskId")]
        [Validation(Required=false)]
        public string DiagnosisTaskId { get; set; }

        [NameInMap("DiagnosisType")]
        [Validation(Required=false)]
        public string DiagnosisType { get; set; }

        [NameInMap("EndDate")]
        [Validation(Required=false)]
        public string EndDate { get; set; }

        [NameInMap("GenerationTaskId")]
        [Validation(Required=false)]
        public string GenerationTaskId { get; set; }

        [NameInMap("PlanId")]
        [Validation(Required=false)]
        public string PlanId { get; set; }

        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        [NameInMap("PublishFrequency")]
        [Validation(Required=false)]
        public int? PublishFrequency { get; set; }

        [NameInMap("ReportConfigRevision")]
        [Validation(Required=false)]
        public long? ReportConfigRevision { get; set; }

        [NameInMap("StartDate")]
        [Validation(Required=false)]
        public string StartDate { get; set; }

        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        [NameInMap("Summary")]
        [Validation(Required=false)]
        public string Summary { get; set; }

        [NameInMap("SupersededBy")]
        [Validation(Required=false)]
        public string SupersededBy { get; set; }

        [NameInMap("Timezone")]
        [Validation(Required=false)]
        public string Timezone { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>WS20261126000000000001</para>
        /// </summary>
        [NameInMap("WebsiteId")]
        [Validation(Required=false)]
        public string WebsiteId { get; set; }

        [NameInMap("Weekdays")]
        [Validation(Required=false)]
        public List<int?> Weekdays { get; set; }

    }

}

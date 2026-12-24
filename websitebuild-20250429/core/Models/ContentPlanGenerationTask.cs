// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class ContentPlanGenerationTask : TeaModel {
        [NameInMap("Analysis")]
        [Validation(Required=false)]
        public ContentPlanGenerationTaskAnalysis Analysis { get; set; }
        public class ContentPlanGenerationTaskAnalysis : TeaModel {
            [NameInMap("Modules")]
            [Validation(Required=false)]
            public List<ContentPlanGenerationTaskAnalysisModules> Modules { get; set; }
            public class ContentPlanGenerationTaskAnalysisModules : TeaModel {
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                [NameInMap("KeyQuestions")]
                [Validation(Required=false)]
                public List<string> KeyQuestions { get; set; }

                [NameInMap("Title")]
                [Validation(Required=false)]
                public string Title { get; set; }

            }

            [NameInMap("ReferenceWritingNotes")]
            [Validation(Required=false)]
            public List<string> ReferenceWritingNotes { get; set; }

            [NameInMap("Summary")]
            [Validation(Required=false)]
            public string Summary { get; set; }

        }

        [NameInMap("AnalysisTaskId")]
        [Validation(Required=false)]
        public string AnalysisTaskId { get; set; }

        [NameInMap("ConfigRevision")]
        [Validation(Required=false)]
        public long? ConfigRevision { get; set; }

        [NameInMap("DiagnosisTaskId")]
        [Validation(Required=false)]
        public string DiagnosisTaskId { get; set; }

        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        [NameInMap("ErrorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        [NameInMap("PlanId")]
        [Validation(Required=false)]
        public string PlanId { get; set; }

        [NameInMap("Progress")]
        [Validation(Required=false)]
        public int? Progress { get; set; }

        [NameInMap("ProjectId")]
        [Validation(Required=false)]
        public string ProjectId { get; set; }

        [NameInMap("ReportConfigRevision")]
        [Validation(Required=false)]
        public long? ReportConfigRevision { get; set; }

        [NameInMap("StaleConfig")]
        [Validation(Required=false)]
        public bool? StaleConfig { get; set; }

        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        [NameInMap("SubmittedAt")]
        [Validation(Required=false)]
        public long? SubmittedAt { get; set; }

        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

        [NameInMap("TaskType")]
        [Validation(Required=false)]
        public string TaskType { get; set; }

        [NameInMap("UpdatedAt")]
        [Validation(Required=false)]
        public long? UpdatedAt { get; set; }

    }

}

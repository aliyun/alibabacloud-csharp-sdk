// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class GetVideoAnalysisOption : TeaModel {
        [NameInMap("ChapterSummary")]
        [Validation(Required=false)]
        public bool? ChapterSummary { get; set; }

        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public bool? Keyword { get; set; }

        [NameInMap("PPT")]
        [Validation(Required=false)]
        public bool? PPT { get; set; }

        [NameInMap("Question")]
        [Validation(Required=false)]
        public bool? Question { get; set; }

        [NameInMap("Summary")]
        [Validation(Required=false)]
        public bool? Summary { get; set; }

        [NameInMap("Transcript")]
        [Validation(Required=false)]
        public bool? Transcript { get; set; }

        [NameInMap("TranscriptChapterSummary")]
        [Validation(Required=false)]
        public bool? TranscriptChapterSummary { get; set; }

        [NameInMap("TranscriptSummary")]
        [Validation(Required=false)]
        public bool? TranscriptSummary { get; set; }

    }

}

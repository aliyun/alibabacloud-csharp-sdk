// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class GetDocumentAnalysisOption : TeaModel {
        [NameInMap("ChapterSummary")]
        [Validation(Required=false)]
        public bool? ChapterSummary { get; set; }

        [NameInMap("ChapterSummaryOption")]
        [Validation(Required=false)]
        public DocumentChapterSummarizeOption ChapterSummaryOption { get; set; }

        [NameInMap("Images")]
        [Validation(Required=false)]
        public bool? Images { get; set; }

        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public bool? Keyword { get; set; }

        [NameInMap("Layouts")]
        [Validation(Required=false)]
        public bool? Layouts { get; set; }

        [NameInMap("Narrator")]
        [Validation(Required=false)]
        public bool? Narrator { get; set; }

        [NameInMap("Question")]
        [Validation(Required=false)]
        public bool? Question { get; set; }

        [NameInMap("Summary")]
        [Validation(Required=false)]
        public bool? Summary { get; set; }

    }

}

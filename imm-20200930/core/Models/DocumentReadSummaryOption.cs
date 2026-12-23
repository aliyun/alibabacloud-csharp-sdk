// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class DocumentReadSummaryOption : TeaModel {
        [NameInMap("ChapterSummarize")]
        [Validation(Required=false)]
        public bool? ChapterSummarize { get; set; }

        [NameInMap("ChapterSummarizeOption")]
        [Validation(Required=false)]
        public DocumentChapterSummarizeOption ChapterSummarizeOption { get; set; }

        [NameInMap("Summarize")]
        [Validation(Required=false)]
        public bool? Summarize { get; set; }

    }

}

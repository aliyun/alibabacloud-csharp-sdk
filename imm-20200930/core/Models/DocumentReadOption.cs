// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class DocumentReadOption : TeaModel {
        [NameInMap("Keyword")]
        [Validation(Required=false)]
        public DocumentReadKeywordOption Keyword { get; set; }

        [NameInMap("Narrator")]
        [Validation(Required=false)]
        public DocumentReadNarratorOption Narrator { get; set; }

        [NameInMap("Question")]
        [Validation(Required=false)]
        public DocumentReadQuestionOption Question { get; set; }

        [NameInMap("Summary")]
        [Validation(Required=false)]
        public DocumentReadSummaryOption Summary { get; set; }

    }

}

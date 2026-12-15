// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AnyTrans20250707.Models
{
    public class CacheTranslateRequest : TeaModel {
        [NameInMap("model")]
        [Validation(Required=false)]
        public string Model { get; set; }

        [NameInMap("operation")]
        [Validation(Required=false)]
        public string Operation { get; set; }

        [NameInMap("srcText")]
        [Validation(Required=false)]
        public string SrcText { get; set; }

        [NameInMap("tgtLang")]
        [Validation(Required=false)]
        public string TgtLang { get; set; }

        [NameInMap("tgtText")]
        [Validation(Required=false)]
        public string TgtText { get; set; }

        [NameInMap("workspaceId")]
        [Validation(Required=false)]
        public string WorkspaceId { get; set; }

    }

}

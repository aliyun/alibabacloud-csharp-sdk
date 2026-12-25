// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Csas20230120.Models
{
    public class DownloadControlMatchExpression : TeaModel {
        [NameInMap("Conditions")]
        [Validation(Required=false)]
        public List<DownloadControlMatchExpressionCondition> Conditions { get; set; }

        [NameInMap("Formula")]
        [Validation(Required=false)]
        public string Formula { get; set; }

    }

}

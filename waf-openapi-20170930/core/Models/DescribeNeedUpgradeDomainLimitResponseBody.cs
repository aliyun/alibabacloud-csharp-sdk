// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20170930.Models
{
    public class DescribeNeedUpgradeDomainLimitResponseBody : TeaModel {
        [NameInMap("NeedUpgrade")]
        [Validation(Required=false)]
        public bool? NeedUpgrade { get; set; }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

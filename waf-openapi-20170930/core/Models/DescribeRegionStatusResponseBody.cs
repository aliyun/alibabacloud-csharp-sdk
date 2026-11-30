// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20170930.Models
{
    public class DescribeRegionStatusResponseBody : TeaModel {
        [NameInMap("InDebt")]
        [Validation(Required=false)]
        public int? InDebt { get; set; }

        [NameInMap("PayType")]
        [Validation(Required=false)]
        public int? PayType { get; set; }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

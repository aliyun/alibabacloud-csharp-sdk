// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20170930.Models
{
    public class DescribeQpsResponseBody : TeaModel {
        [NameInMap("Items")]
        [Validation(Required=false)]
        public DescribeQpsResponseBodyItems Items { get; set; }
        public class DescribeQpsResponseBodyItems : TeaModel {
            [NameInMap("Qps")]
            [Validation(Required=false)]
            public List<string> Qps { get; set; }

        }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("TimeScope")]
        [Validation(Required=false)]
        public DescribeQpsResponseBodyTimeScope TimeScope { get; set; }
        public class DescribeQpsResponseBodyTimeScope : TeaModel {
            [NameInMap("End")]
            [Validation(Required=false)]
            public long? End { get; set; }

            [NameInMap("Start")]
            [Validation(Required=false)]
            public long? Start { get; set; }

            [NameInMap("Step")]
            [Validation(Required=false)]
            public int? Step { get; set; }

        }

    }

}

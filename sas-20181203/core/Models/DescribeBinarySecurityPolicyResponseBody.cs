// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeBinarySecurityPolicyResponseBody : TeaModel {
        [NameInMap("BinarySecurityPolicy")]
        [Validation(Required=false)]
        public DescribeBinarySecurityPolicyResponseBodyBinarySecurityPolicy BinarySecurityPolicy { get; set; }
        public class DescribeBinarySecurityPolicyResponseBodyBinarySecurityPolicy : TeaModel {
            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            [NameInMap("Namespaces")]
            [Validation(Required=false)]
            public List<string> Namespaces { get; set; }

            [NameInMap("Policy")]
            [Validation(Required=false)]
            public Dictionary<string, object> Policy { get; set; }

            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

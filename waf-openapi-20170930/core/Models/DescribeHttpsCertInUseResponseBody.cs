// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20170930.Models
{
    public class DescribeHttpsCertInUseResponseBody : TeaModel {
        [NameInMap("CertContent")]
        [Validation(Required=false)]
        public string CertContent { get; set; }

        [NameInMap("CertId")]
        [Validation(Required=false)]
        public string CertId { get; set; }

        [NameInMap("CertKey")]
        [Validation(Required=false)]
        public string CertKey { get; set; }

        [NameInMap("CertName")]
        [Validation(Required=false)]
        public string CertName { get; set; }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

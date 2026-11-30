// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Waf_openapi20170930.Models
{
    public class DescribeDomainNamesResponseBody : TeaModel {
        [NameInMap("DomainNames")]
        [Validation(Required=false)]
        public DescribeDomainNamesResponseBodyDomainNames DomainNames { get; set; }
        public class DescribeDomainNamesResponseBodyDomainNames : TeaModel {
            [NameInMap("DomainName")]
            [Validation(Required=false)]
            public List<string> DomainName { get; set; }

        }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

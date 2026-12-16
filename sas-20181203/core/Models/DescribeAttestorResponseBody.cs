// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DescribeAttestorResponseBody : TeaModel {
        [NameInMap("Attestor")]
        [Validation(Required=false)]
        public DescribeAttestorResponseBodyAttestor Attestor { get; set; }
        public class DescribeAttestorResponseBodyAttestor : TeaModel {
            [NameInMap("KeyId")]
            [Validation(Required=false)]
            public string KeyId { get; set; }

            [NameInMap("KeyRegionId")]
            [Validation(Required=false)]
            public string KeyRegionId { get; set; }

            [NameInMap("KeyVersionId")]
            [Validation(Required=false)]
            public string KeyVersionId { get; set; }

            [NameInMap("Name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            [NameInMap("Remark")]
            [Validation(Required=false)]
            public string Remark { get; set; }

        }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

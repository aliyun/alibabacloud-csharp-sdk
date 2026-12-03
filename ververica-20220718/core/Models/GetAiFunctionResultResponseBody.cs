// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class GetAiFunctionResultResponseBody : TeaModel {
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetAiFunctionResultResponseBodyData Data { get; set; }
        public class GetAiFunctionResultResponseBodyData : TeaModel {
            [NameInMap("dt")]
            [Validation(Required=false)]
            public string Dt { get; set; }

            [NameInMap("functionName")]
            [Validation(Required=false)]
            public string FunctionName { get; set; }

            [NameInMap("functionVersion")]
            [Validation(Required=false)]
            public string FunctionVersion { get; set; }

            [NameInMap("outputs")]
            [Validation(Required=false)]
            public Dictionary<string, string> Outputs { get; set; }

            [NameInMap("requestId")]
            [Validation(Required=false)]
            public string RequestId { get; set; }

            [NameInMap("status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        [NameInMap("errorMessage")]
        [Validation(Required=false)]
        public string ErrorMessage { get; set; }

        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}

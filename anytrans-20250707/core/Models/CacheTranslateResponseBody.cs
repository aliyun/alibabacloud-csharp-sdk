// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AnyTrans20250707.Models
{
    public class CacheTranslateResponseBody : TeaModel {
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        [NameInMap("data")]
        [Validation(Required=false)]
        public CacheTranslateResponseBodyData Data { get; set; }
        public class CacheTranslateResponseBodyData : TeaModel {
            [NameInMap("hit")]
            [Validation(Required=false)]
            public bool? Hit { get; set; }

            [NameInMap("targetText")]
            [Validation(Required=false)]
            public string TargetText { get; set; }

            [NameInMap("updated")]
            [Validation(Required=false)]
            public bool? Updated { get; set; }

        }

        [NameInMap("httpStatusCode")]
        [Validation(Required=false)]
        public string HttpStatusCode { get; set; }

        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("success")]
        [Validation(Required=false)]
        public string Success { get; set; }

    }

}

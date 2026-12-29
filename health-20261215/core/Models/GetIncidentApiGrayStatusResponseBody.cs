// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Health20261215.Models
{
    public class GetIncidentApiGrayStatusResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        /// <summary>
        /// <para>OpenAPI灰度状态</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetIncidentApiGrayStatusResponseBodyData Data { get; set; }
        public class GetIncidentApiGrayStatusResponseBodyData : TeaModel {
            /// <summary>
            /// <para>是否在OpenAPI灰度内</para>
            /// </summary>
            [NameInMap("OpenApiEnabled")]
            [Validation(Required=false)]
            public bool? OpenApiEnabled { get; set; }

            [NameInMap("Uid")]
            [Validation(Required=false)]
            public string Uid { get; set; }

        }

        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}

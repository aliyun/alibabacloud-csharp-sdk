// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class UpdateNetworkAccessResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The change result of the multi-tenant gateway. A successful request only indicates that the request is accepted or the original operation is returned. Check whether the status in the summary is Succeeded to confirm completion. The original response is retained for common gateways.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public UpdateNetworkAccessResponseBodyData Data { get; set; }
        public class UpdateNetworkAccessResponseBodyData : TeaModel {
            [NameInMap("networkAccessOperation")]
            [Validation(Required=false)]
            public GatewayNetworkAccessOperation NetworkAccessOperation { get; set; }

        }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>019F3F7D-9EC4-5F8B-A3F7-97E1369C31BD</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

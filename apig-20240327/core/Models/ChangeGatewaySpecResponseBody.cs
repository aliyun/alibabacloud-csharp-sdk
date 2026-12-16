// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ChangeGatewaySpecResponseBody : TeaModel {
        /// <summary>
        /// <para>Ok indicates that the transaction has been accepted. If the call fails, handle the error based on the HTTP status code and specific error code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>Returned when the order ID can be determined, and contains the string orderId. Omitted when the transaction is accepted but the order ID cannot be determined.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;orderId&quot;:&quot;2000000000000001&quot;}</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ChangeGatewaySpecResponseBodyData Data { get; set; }
        public class ChangeGatewaySpecResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Optional. Returned when the transaction is accepted and the unique order ID can be determined. If omitted, you can query the order in the Order Center by gateway instance and submission time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2000000000000001</para>
            /// </summary>
            [NameInMap("orderId")]
            [Validation(Required=false)]
            public string OrderId { get; set; }

        }

        /// <summary>
        /// <para>The specific cause returned when the call fails. This field is omitted in a successful response. The example shows the error description returned when the specified gateway does not exist.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The specified gateway is not found.</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The unique identifier for this API call. You can provide this ID when troubleshooting request issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6E3C4A29-B3D1-4D51-A35E-904B077F21BC</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

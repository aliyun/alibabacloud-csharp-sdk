// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class CreateGatewayResponseBody : TeaModel {
        /// <summary>
        /// <para>The response status code. Ok is returned when the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data, which contains the ID of the newly created gateway.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public CreateGatewayResponseBodyData Data { get; set; }
        public class CreateGatewayResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The ID of the newly created gateway.</para>
            /// 
            /// <b>Example:</b>
            /// <para>gw-cq2vundlhtg***</para>
            /// </summary>
            [NameInMap("gatewayId")]
            [Validation(Required=false)]
            public string GatewayId { get; set; }

        }

        /// <summary>
        /// <para>The response message, which describes the request processing result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID, which is used to track the current call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>9CDE3E69-69C2-5402-83AD-ACA80B1AF35B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

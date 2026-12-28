// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class VerifyItsmOperatorResponseBody : TeaModel {
        /// <summary>
        /// <para>The operator information returned after the verification code is verified. The information includes the operator name and operation token.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public VerifyItsmOperatorResponseBodyData Data { get; set; }
        public class VerifyItsmOperatorResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The name of the contact who passed the verification code check.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Li Ming</para>
            /// </summary>
            [NameInMap("operator")]
            [Validation(Required=false)]
            public string Operator { get; set; }

            /// <summary>
            /// <para>The operation token issued after the verification code is verified. This token is used to identify the operator in subsequent event operations.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[REDACTED JWT]</para>
            /// </summary>
            [NameInMap("token")]
            [Validation(Required=false)]
            public string Token { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>A1B2C3D4-E5F6-47A8-9B01-C2D3E4F56789</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

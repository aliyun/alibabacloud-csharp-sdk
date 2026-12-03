// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class GetMobileResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// <list type="bullet">
        /// <item><description>A value of OK indicates that the request is successful.</description></item>
        /// <item><description>For other error codes, see <a href="https://help.aliyun.com/document_detail/85198.html">Server API response codes</a>.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The struct.</para>
        /// </summary>
        [NameInMap("GetMobileResultDTO")]
        [Validation(Required=false)]
        public GetMobileResponseBodyGetMobileResultDTO GetMobileResultDTO { get; set; }
        public class GetMobileResponseBodyGetMobileResultDTO : TeaModel {
            /// <summary>
            /// <para>The retrieved mobile phone number.</para>
            /// <remarks>
            /// <para>Notice: The example value of this field is desensitized. An 11-digit plaintext mobile phone number is returned when the number is successfully retrieved.</para>
            /// </remarks>
            /// 
            /// <b>Example:</b>
            /// <para>139****1234</para>
            /// </summary>
            [NameInMap("Mobile")]
            [Validation(Required=false)]
            public string Mobile { get; set; }

        }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Request succeeded</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>8906582E-6722</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

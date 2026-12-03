// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class CheckSmsVerifyCodeResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The status code of the API request.</para>
        /// <list type="bullet">
        /// <item><description><para>A value of OK indicates that the request succeeded.</para>
        /// </description></item>
        /// <item><description><para>For other error codes, see <a href="https://www.alibabacloud.com/help/en/pnvs/developer-reference/api-return-code">Return codes</a>.
        /// <notice>A successful API request does not mean that the SMS verification code verification succeeded. The verification result is subject only to the return value of the <c>Model.VerifyResult</c> parameter.</notice></para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The description of the status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request result data.</para>
        /// </summary>
        [NameInMap("Model")]
        [Validation(Required=false)]
        public CheckSmsVerifyCodeResponseBodyModel Model { get; set; }
        public class CheckSmsVerifyCodeResponseBodyModel : TeaModel {
            /// <summary>
            /// <para>The external serial number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1212312</para>
            /// </summary>
            [NameInMap("OutId")]
            [Validation(Required=false)]
            public string OutId { get; set; }

            /// <summary>
            /// <para>The SMS verification code verification result. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para>PASS: The SMS verification code verification succeeded.</para>
            /// </description></item>
            /// <item><description><para>UNKNOWN: The SMS verification code verification failed.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>PASS</para>
            /// </summary>
            [NameInMap("VerifyResult")]
            [Validation(Required=false)]
            public string VerifyResult { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CF8854E5-DB21-3E5D-A9B1-DDC752FD7384</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the API call succeeded. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: The API call succeeded.</para>
        /// </description></item>
        /// <item><description><para>false: The API call failed.
        /// <notice>A successful API call does not mean that the SMS verification code verification succeeded. The verification result is subject only to the return value of the <c>Model.VerifyResult</c> parameter.</notice></para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}

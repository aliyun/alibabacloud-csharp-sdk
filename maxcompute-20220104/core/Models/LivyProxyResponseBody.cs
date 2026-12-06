// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class LivyProxyResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code, response headers, and response body returned by the Livy server.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public LivyProxyResponseBodyData Data { get; set; }
        public class LivyProxyResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The HTTP response body returned by the Livy server, encoded in Base64.</para>
            /// 
            /// <b>Example:</b>
            /// <para>eyJpZCI6MCwic3RhdGUiOiJpZGxlIiwia2luZCI6InB5c3BhcmsifQ==</para>
            /// </summary>
            [NameInMap("body")]
            [Validation(Required=false)]
            public string Body { get; set; }

            /// <summary>
            /// <para>The HTTP status code returned by the Livy server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("code")]
            [Validation(Required=false)]
            public int? Code { get; set; }

            /// <summary>
            /// <para>The HTTP response headers returned by the Livy server.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Content-Type&quot;:&quot;application/json&quot;}</para>
            /// </summary>
            [NameInMap("headers")]
            [Validation(Required=false)]
            public Dictionary<string, string> Headers { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the API request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Bad Request</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the API request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid request parameter.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the API request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>688003E1-D1B4-5468-957E-2FFB3AC8D79B</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

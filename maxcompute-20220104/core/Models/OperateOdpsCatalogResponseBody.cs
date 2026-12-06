// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class OperateOdpsCatalogResponseBody : TeaModel {
        /// <summary>
        /// <para>The response returned when the catalog API operation is successfully executed, including the HTTP status code, status text, response headers, and body.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public OperateOdpsCatalogResponseBodyData Data { get; set; }
        public class OperateOdpsCatalogResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The body string returned by the catalog. The specific structure is determined by the target API operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;semanticSpecs&quot;:[]}</para>
            /// </summary>
            [NameInMap("body")]
            [Validation(Required=false)]
            public string Body { get; set; }

            /// <summary>
            /// <para>The HTTP response headers returned by the catalog. The key is the header name and the value is the corresponding string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Content-Type&quot;:&quot;application/json; charset=utf-8&quot;}</para>
            /// </summary>
            [NameInMap("headers")]
            [Validation(Required=false)]
            public Dictionary<string, string> Headers { get; set; }

            /// <summary>
            /// <para>The HTTP status text of the catalog response. This field can be empty if the response does not provide a status text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>OK</para>
            /// </summary>
            [NameInMap("message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The HTTP status code returned by the catalog API operation.</para>
            /// 
            /// <b>Example:</b>
            /// <para>200</para>
            /// </summary>
            [NameInMap("statusCode")]
            [Validation(Required=false)]
            public int? StatusCode { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>AccessDenied</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Access denied.</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code in the API result. You can omit this field when the call is successful. For the status code of the catalog, see data.statusCode.</para>
        /// 
        /// <b>Example:</b>
        /// <para>403</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The unique identifier of the API request, which can be used to troubleshoot call issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>3B5C4DB9-6E9F-4D68-9BA1-4E516A7B42CE</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

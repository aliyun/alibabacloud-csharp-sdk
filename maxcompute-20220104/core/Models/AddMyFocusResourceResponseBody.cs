// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class AddMyFocusResourceResponseBody : TeaModel {
        /// <summary>
        /// <para>The focused resource that is successfully added. The response returns the resource type, name, and extended information from the request.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public AddMyFocusResourceResponseBodyData Data { get; set; }
        public class AddMyFocusResourceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The optional extended information saved with the focus entry. The console saves the region where the resource is located as a JSON string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;regionId&quot;:&quot;cn-hangzhou&quot;}</para>
            /// </summary>
            [NameInMap("resExt")]
            [Validation(Required=false)]
            public string ResExt { get; set; }

            /// <summary>
            /// <para>The name of the resource to focus on. Use the project name for projects and the quota name for quotas.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_project</para>
            /// </summary>
            [NameInMap("resName")]
            [Validation(Required=false)]
            public string ResName { get; set; }

            /// <summary>
            /// <para>The type of the resource to focus on. Use PROJECT for projects.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROJECT</para>
            /// </summary>
            [NameInMap("resType")]
            [Validation(Required=false)]
            public string ResType { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ILLEGAL_ARGUMENT</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>resType cannot be empty</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code corresponding to the error response. The example shows the status code for a request parameter validation failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID of the current call. You can use this ID to query request logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

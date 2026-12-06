// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListMyFocusResourceResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of resources that match the filter conditions. If no resources match the conditions, an empty list is returned.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public List<ListMyFocusResourceResponseBodyData> Data { get; set; }
        public class ListMyFocusResourceResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The extended information saved in the watchlist entry. The console saves the region of the resource as a JSON string.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;regionId&quot;:&quot;cn-hangzhou&quot;}</para>
            /// </summary>
            [NameInMap("resExt")]
            [Validation(Required=false)]
            public string ResExt { get; set; }

            /// <summary>
            /// <para>The project name or quota name of the watchlist entry.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_project</para>
            /// </summary>
            [NameInMap("resName")]
            [Validation(Required=false)]
            public string ResName { get; set; }

            /// <summary>
            /// <para>The resource type of the watchlist entry. The value is PROJECT for projects.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PROJECT</para>
            /// </summary>
            [NameInMap("resType")]
            [Validation(Required=false)]
            public string ResType { get; set; }

        }

        /// <summary>
        /// <para>The error code returned when the call fails. The example indicates an internal server error.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INTERNAL_SERVER_ERROR</para>
        /// </summary>
        [NameInMap("errorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the call fails. The example indicates a database operation failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Database operation failed</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code of the error response. The example indicates that the server encountered an unexpected exception.</para>
        /// 
        /// <b>Example:</b>
        /// <para>500</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The request ID of the current call, which can be used to query request logs and troubleshoot exceptions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class ReportGenerationTargetResponseBody : TeaModel {
        /// <summary>
        /// <para>The access denial details returned by the gateway, typically a JSON string. Used only when authentication fails and the gateway provides details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>Specifies whether retries are allowed for error responses. If true is returned, you can determine whether to retry based on the error message.</para>
        /// </summary>
        [NameInMap("AllowRetry")]
        [Validation(Required=false)]
        public bool? AllowRetry { get; set; }

        /// <summary>
        /// <para>The application name returned in the response. Used to identify the service that generated the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msea-app-builder</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The dynamic error code returned in the response. Used to supplement error diagnostics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INVALID_ARGUMENT</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic error message returned in the response. Used to supplement the error context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid BizId parameter</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The list of parameters for the error message. Returned only when the error response contains parameters.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The acceptance result of the submission. Check Result to determine whether the request is registered, conflicted, or rejected.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public ReportGenerationTargetResponseBodyModule Module { get; set; }
        public class ReportGenerationTargetResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The result status. RECEIVED indicates registration or identical resubmission. CONFLICT indicates a conflict with registered content. REJECTED indicates that the request does not meet parameter, access scope, or binding requirements.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RECEIVED</para>
            /// </summary>
            [NameInMap("Result")]
            [Validation(Required=false)]
            public string Result { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the API request. Used to associate request logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6C6B99AC-39EC-5350-874C-204128C905E6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The root cause error code returned in the response. Used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM.ERROR</para>
        /// </summary>
        [NameInMap("RootErrorCode")]
        [Validation(Required=false)]
        public string RootErrorCode { get; set; }

        /// <summary>
        /// <para>The root cause error message returned in the response. Used for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>System error</para>
        /// </summary>
        [NameInMap("RootErrorMsg")]
        [Validation(Required=false)]
        public string RootErrorMsg { get; set; }

        /// <summary>
        /// <para>The synchronous execution flag in the common response. For the business processing result, see Module.</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}

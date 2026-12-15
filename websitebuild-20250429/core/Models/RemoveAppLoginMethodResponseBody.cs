// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class RemoveAppLoginMethodResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial returned by the gateway, typically a JSON string. This parameter is used only when authentication fails and the gateway provides details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>Indicates whether retries are allowed for error responses. If true is returned, you can determine whether to retry based on the error message.</para>
        /// </summary>
        [NameInMap("AllowRetry")]
        [Validation(Required=false)]
        public bool? AllowRetry { get; set; }

        /// <summary>
        /// <para>The application name returned in the response, which is used to locate the service that generated the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msea-app-builder</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The dynamic error code returned in the response, which is used to supplement error diagnostics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INVALID_ARGUMENT</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic error message returned in the response, which is used to supplement the error context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The BizId parameter is invalid</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The list of parameters for the error message. This parameter is returned only when the error response contains parameters.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The logon method removal result, which includes the ID of the operated logon method and the removal status.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public RemoveAppLoginMethodResponseBodyModule Module { get; set; }
        public class RemoveAppLoginMethodResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The ID of the logon method in lowercase UUID format. You can obtain the ID from the registration result or the list.</para>
            /// 
            /// <b>Example:</b>
            /// <para>45d2f3e5-e67c-4fa9-81b4-b475cb9e843e</para>
            /// </summary>
            [NameInMap("LoginMethodId")]
            [Validation(Required=false)]
            public string LoginMethodId { get; set; }

            /// <summary>
            /// <para>Indicates whether a valid record was removed. A value of true indicates that a valid record was removed. A value of false indicates that the instance does not have the valid record. If you retry the same request, the original receipt is returned.</para>
            /// </summary>
            [NameInMap("Removed")]
            [Validation(Required=false)]
            public bool? Removed { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the API request, which is used to correlate request logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6C6B99AC-39EC-5350-874C-204128C905E6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The root cause error code returned in the response for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM.ERROR</para>
        /// </summary>
        [NameInMap("RootErrorCode")]
        [Validation(Required=false)]
        public string RootErrorCode { get; set; }

        /// <summary>
        /// <para>The root cause error message returned in the response for troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>System exception</para>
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

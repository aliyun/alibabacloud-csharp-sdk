// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class AddAppLoginMethodResponseBody : TeaModel {
        /// <summary>
        /// <para>The access denial details returned by the gateway, typically a JSON string. This parameter is used only when authentication fails and the gateway provides details.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>Specifies whether the error response allows retries. If true is returned, you can determine whether to retry based on the error message.</para>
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
        /// <para>Invalid BizId parameter</para>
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
        /// <para>The registered logon method, which includes the logon method ID, type, masked logon identifier, and registration time.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public AddAppLoginMethodResponseBodyModule Module { get; set; }
        public class AddAppLoginMethodResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The registration time in ISO 8601 format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-06T08:40:00Z</para>
            /// </summary>
            [NameInMap("CreatedAt")]
            [Validation(Required=false)]
            public string CreatedAt { get; set; }

            /// <summary>
            /// <para>The application logon method ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>45d2f3e5-e67c-4fa9-81b4-b475cb9e843e</para>
            /// </summary>
            [NameInMap("LoginMethodId")]
            [Validation(Required=false)]
            public string LoginMethodId { get; set; }

            /// <summary>
            /// <para>The masked logon identifier. For a mobile phone number, only the first three digits and the last four digits are displayed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>138****0000</para>
            /// </summary>
            [NameInMap("MaskedIdentifier")]
            [Validation(Required=false)]
            public string MaskedIdentifier { get; set; }

            /// <summary>
            /// <para>The logon method type. The initial version supports PHONE_OTP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>PHONE_OTP</para>
            /// </summary>
            [NameInMap("Type")]
            [Validation(Required=false)]
            public string Type { get; set; }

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
        /// <para>The root cause error code returned in the response for issue troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM.ERROR</para>
        /// </summary>
        [NameInMap("RootErrorCode")]
        [Validation(Required=false)]
        public string RootErrorCode { get; set; }

        /// <summary>
        /// <para>The root cause error description returned in the response for issue troubleshooting.</para>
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

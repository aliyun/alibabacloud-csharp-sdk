// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class VerifyAppInstanceLoginForPartnerResponseBody : TeaModel {
        /// <summary>
        /// <para>The access denial details returned by the gateway, typically a JSON string. This is used only when authentication fails and the gateway provides details.</para>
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
        /// <para>The application name returned in the response. It is used to locate the service that generated the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msea-app-builder</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The dynamic error code returned in the response. It is used to supplement error diagnostics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INVALID_ARGUMENT</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic error message returned in the response. It is used to supplement the error context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid BizId parameter</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The list of parameters for the error message. This is returned only when the error response contains parameters.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The result of the login step. Returns Flow when sending or resending the code, and returns session information when the verification succeeds.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public VerifyAppInstanceLoginForPartnerResponseBodyModule Module { get; set; }
        public class VerifyAppInstanceLoginForPartnerResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The member authorization revision number at the time of issuance. This is returned only upon successful verification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AuthRevision")]
            [Validation(Required=false)]
            public long? AuthRevision { get; set; }

            /// <summary>
            /// <para>The expiration time in ISO 8601 UTC format. The latest possible time is when the instance expires. This is returned only upon successful verification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-06T16:40:00Z</para>
            /// </summary>
            [NameInMap("ExpiresAt")]
            [Validation(Required=false)]
            public string ExpiresAt { get; set; }

            /// <summary>
            /// <para>The login flow returned when the v2 status is CONTINUE.</para>
            /// </summary>
            [NameInMap("Flow")]
            [Validation(Required=false)]
            public AppLoginFlow Flow { get; set; }

            /// <summary>
            /// <para>The scope. The current value is CHAT_WORKBENCH. This is returned only upon successful verification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CHAT_WORKBENCH</para>
            /// </summary>
            [NameInMap("Scope")]
            [Validation(Required=false)]
            public string Scope { get; set; }

            /// <summary>
            /// <para>The session reference for the current site returned upon successful verification. Keep this reference secure.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ws2.bm90LWEtcmVhbC1zZXNzaW9uLXRva2VuLWV4YW1wbGU</para>
            /// </summary>
            [NameInMap("SessionRef")]
            [Validation(Required=false)]
            public string SessionRef { get; set; }

            /// <summary>
            /// <para>Returns CONTINUE when sending or resending the code, and returns AUTHENTICATED when the verification succeeds.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AUTHENTICATED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the API request. It is used to correlate request logs and troubleshoot issues.</para>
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
        /// <para>The synchronous execution flag in the common response. Refer to Module for the business processing result.</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class VerifyAppInstanceLoginForPartnerResponseBody : TeaModel {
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
        /// <para>Specifies whether retries are allowed for error responses. If true is returned, you can determine whether to retry based on the error message.</para>
        /// </summary>
        [NameInMap("AllowRetry")]
        [Validation(Required=false)]
        public bool? AllowRetry { get; set; }

        /// <summary>
        /// <para>The application name carried in the response, which is used to locate the service that generated the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msea-app-builder</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The dynamic error code carried in the response, which is used to supplement error diagnostics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INVALID_ARGUMENT</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic error message carried in the response, which is used to supplement the error context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The BizId parameter is invalid</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The list of parameters for the error message. This parameter is returned only when the error response carries parameters.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The logon step result. Flow is returned when a code is sent or resent. Session information is returned when the code is verified.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public VerifyAppInstanceLoginForPartnerResponseBodyModule Module { get; set; }
        public class VerifyAppInstanceLoginForPartnerResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The member authorization revision number at the time of issuance. This parameter is returned only upon successful verification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("AuthRevision")]
            [Validation(Required=false)]
            public long? AuthRevision { get; set; }

            /// <summary>
            /// <para>The expiration time in ISO 8601 UTC format. The latest expiration time is the time when the instance expires. This parameter is returned only upon successful verification.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-12-06T16:40:00Z</para>
            /// </summary>
            [NameInMap("ExpiresAt")]
            [Validation(Required=false)]
            public string ExpiresAt { get; set; }

            /// <summary>
            /// <para>The logon flow returned when the status is CONTINUE in v2.</para>
            /// </summary>
            [NameInMap("Flow")]
            [Validation(Required=false)]
            public AppLoginFlow Flow { get; set; }

            /// <summary>
            /// <para>The scope. The current value is CHAT_WORKBENCH. This parameter is returned only upon successful verification.</para>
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
            /// <para>The status. CONTINUE is returned when a code is sent or resent. AUTHENTICATED is returned when the code is successfully verified.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AUTHENTICATED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the API request, which is used to associate request logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>6C6B99AC-39EC-5350-874C-204128C905E6</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The root cause error code carried in the response for issue troubleshooting.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SYSTEM.ERROR</para>
        /// </summary>
        [NameInMap("RootErrorCode")]
        [Validation(Required=false)]
        public string RootErrorCode { get; set; }

        /// <summary>
        /// <para>The root cause error description carried in the response for issue troubleshooting.</para>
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

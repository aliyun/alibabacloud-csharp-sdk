// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class StartAppInstanceLoginForPartnerResponseBody : TeaModel {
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
        /// <para>Indicates whether retries are allowed for error responses. If true is returned, you can decide whether to retry based on the error message.</para>
        /// </summary>
        [NameInMap("AllowRetry")]
        [Validation(Required=false)]
        public bool? AllowRetry { get; set; }

        /// <summary>
        /// <para>The application name returned in the response, used to locate the service that generated the response.</para>
        /// 
        /// <b>Example:</b>
        /// <para>msea-app-builder</para>
        /// </summary>
        [NameInMap("AppName")]
        [Validation(Required=false)]
        public string AppName { get; set; }

        /// <summary>
        /// <para>The dynamic error code returned in the response, used to supplement error diagnostics.</para>
        /// 
        /// <b>Example:</b>
        /// <para>INVALID_ARGUMENT</para>
        /// </summary>
        [NameInMap("DynamicCode")]
        [Validation(Required=false)]
        public string DynamicCode { get; set; }

        /// <summary>
        /// <para>The dynamic error message returned in the response, used to supplement error context.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The BizId parameter is invalid</para>
        /// </summary>
        [NameInMap("DynamicMessage")]
        [Validation(Required=false)]
        public string DynamicMessage { get; set; }

        /// <summary>
        /// <para>The parameter list of the error message. Returned only when the error response carries parameters.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The logon initiation result. Returns a flow or a challenge based on the selected mode.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public StartAppInstanceLoginForPartnerResponseBodyModule Module { get; set; }
        public class StartAppInstanceLoginForPartnerResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The instance logon challenge.</para>
            /// </summary>
            [NameInMap("Challenge")]
            [Validation(Required=false)]
            public StartAppInstanceLoginForPartnerResponseBodyModuleChallenge Challenge { get; set; }
            public class StartAppInstanceLoginForPartnerResponseBodyModuleChallenge : TeaModel {
                /// <summary>
                /// <para>The logon challenge ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>3ef1fb5b-ddcf-4050-b3e2-294cc8fa4538</para>
                /// </summary>
                [NameInMap("ChallengeId")]
                [Validation(Required=false)]
                public string ChallengeId { get; set; }

                /// <summary>
                /// <para>The challenge validity period in seconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>300</para>
                /// </summary>
                [NameInMap("ExpiresIn")]
                [Validation(Required=false)]
                public int? ExpiresIn { get; set; }

                /// <summary>
                /// <para>The wait time in seconds before the verification code can be resent.</para>
                /// 
                /// <b>Example:</b>
                /// <para>60</para>
                /// </summary>
                [NameInMap("ResendAfterSeconds")]
                [Validation(Required=false)]
                public int? ResendAfterSeconds { get; set; }

                /// <summary>
                /// <para>The logon method type. The first version supports PHONE_OTP.</para>
                /// 
                /// <b>Example:</b>
                /// <para>PHONE_OTP</para>
                /// </summary>
                [NameInMap("Type")]
                [Validation(Required=false)]
                public string Type { get; set; }

            }

            /// <summary>
            /// <para>The logon flow returned when the v2 status is CONTINUE.</para>
            /// </summary>
            [NameInMap("Flow")]
            [Validation(Required=false)]
            public AppLoginFlow Flow { get; set; }

            /// <summary>
            /// <para>The status. Returns CONTINUE for v2 and CHALLENGE_REQUIRED upon success in legacy mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CONTINUE</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the API request, used to correlate request logs and troubleshoot issues.</para>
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
        /// <para>System exception</para>
        /// </summary>
        [NameInMap("RootErrorMsg")]
        [Validation(Required=false)]
        public string RootErrorMsg { get; set; }

        /// <summary>
        /// <para>The synchronous execution flag in the common response. Check Module for the business processing result.</para>
        /// </summary>
        [NameInMap("Synchro")]
        [Validation(Required=false)]
        public bool? Synchro { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class ListAppLoginMethodsResponseBody : TeaModel {
        /// <summary>
        /// <para>The access denial details returned by the gateway, typically a JSON string. This field is used only when authentication fails and the gateway provides details.</para>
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
        /// <para>The list of parameters for the error message. This field is returned only when the error response contains parameters.</para>
        /// </summary>
        [NameInMap("ErrorArgs")]
        [Validation(Required=false)]
        public List<object> ErrorArgs { get; set; }

        /// <summary>
        /// <para>The reserved pagination field. The current implementation does not return results by page, so this field is typically not returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The list of currently valid logon methods and allowed registration types for the instance.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public ListAppLoginMethodsResponseBodyModule Module { get; set; }
        public class ListAppLoginMethodsResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The list of valid logon methods. An empty array is returned if no methods are currently available.</para>
            /// </summary>
            [NameInMap("LoginMethods")]
            [Validation(Required=false)]
            public List<ListAppLoginMethodsResponseBodyModuleLoginMethods> LoginMethods { get; set; }
            public class ListAppLoginMethodsResponseBodyModuleLoginMethods : TeaModel {
                /// <summary>
                /// <para>The time when the logon method was added, in ISO 8601 format.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-12-06T08:40:00Z</para>
                /// </summary>
                [NameInMap("CreatedAt")]
                [Validation(Required=false)]
                public string CreatedAt { get; set; }

                /// <summary>
                /// <para>The application logon method ID, which can be passed to RemoveAppLoginMethod.</para>
                /// 
                /// <b>Example:</b>
                /// <para>45d2f3e5-e67c-4fa9-81b4-b475cb9e843e</para>
                /// </summary>
                [NameInMap("LoginMethodId")]
                [Validation(Required=false)]
                public string LoginMethodId { get; set; }

                /// <summary>
                /// <para>The masked logon identifier. For phone numbers, only the first three and last four digits are displayed.</para>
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
            /// <para>The registration types allowed for the instance. The formal logon mode supports PHONE_OTP.</para>
            /// </summary>
            [NameInMap("SupportedTypes")]
            [Validation(Required=false)]
            public List<string> SupportedTypes { get; set; }

        }

        /// <summary>
        /// <para>The reserved pagination cursor field. The current implementation does not have subsequent pages, so this field is typically not returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>page-cursor-example-001</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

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

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Polardbx20200202.Models
{
    public class QueryShowResponseBody : TeaModel {
        /// <summary>
        /// <para>The diagnostic details returned when the request is denied by permission verification.</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public QueryShowResponseBodyAccessDeniedDetail AccessDeniedDetail { get; set; }
        public class QueryShowResponseBodyAccessDeniedDetail : TeaModel {
            /// <summary>
            /// <para>The operation checked in this authentication.</para>
            /// 
            /// <b>Example:</b>
            /// <para>polardbx:QueryShow</para>
            /// </summary>
            [NameInMap("AuthAction")]
            [Validation(Required=false)]
            public string AuthAction { get; set; }

            /// <summary>
            /// <para>The identity type that initiated the call.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SubUser</para>
            /// </summary>
            [NameInMap("AuthPrincipalType")]
            [Validation(Required=false)]
            public string AuthPrincipalType { get; set; }

            /// <summary>
            /// <para>The encoded information used for RAM permission diagnostics.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AQIBIAAAAMDAbkn...jHF4TLvjT8hp17I0RFKObkV4=</para>
            /// </summary>
            [NameInMap("EncodedDiagnosticMessage")]
            [Validation(Required=false)]
            public string EncodedDiagnosticMessage { get; set; }

            /// <summary>
            /// <para>The permission denial type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ImplicitDeny</para>
            /// </summary>
            [NameInMap("NoPermissionType")]
            [Validation(Required=false)]
            public string NoPermissionType { get; set; }

            /// <summary>
            /// <para>The policy type that caused the denial.</para>
            /// 
            /// <b>Example:</b>
            /// <para>AccountLevelIdentityBasedPolicy</para>
            /// </summary>
            [NameInMap("PolicyType")]
            [Validation(Required=false)]
            public string PolicyType { get; set; }

        }

        /// <summary>
        /// <para>The results of the current page. Each object in the array represents a row, and the field names use the column names returned by the kernel. The columns vary with the query type and kernel version. SQL NULL is represented as the string <c>&quot;null&quot;</c>. An empty array is returned when the result is empty.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<Dictionary<string, object>> Data { get; set; }

        /// <summary>
        /// <para>The description of the call result. It can be an empty string when the call is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Unable to connect to the instance</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The page number returned in this call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of rows per page for this request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID, used to troubleshoot this call.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1090E608-D26F-5A08-BAE3-80D350E9FE20</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the call was successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The total number of rows for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("TotalNumber")]
        [Validation(Required=false)]
        public int? TotalNumber { get; set; }

    }

}

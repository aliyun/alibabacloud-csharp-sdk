// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class PageQueryProjectUserInfoResponseBody : TeaModel {
        /// <summary>
        /// <para>The project members and pagination information returned based on the filter conditions.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public PageQueryProjectUserInfoResponseBodyData Data { get; set; }
        public class PageQueryProjectUserInfoResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The page number of the current query.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public long? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page requested.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public long? PageSize { get; set; }

            /// <summary>
            /// <para>The list of members on the current page.</para>
            /// </summary>
            [NameInMap("projectUserInfoList")]
            [Validation(Required=false)]
            public List<PageQueryProjectUserInfoResponseBodyDataProjectUserInfoList> ProjectUserInfoList { get; set; }
            public class PageQueryProjectUserInfoResponseBodyDataProjectUserInfoList : TeaModel {
                /// <summary>
                /// <para>The account type. sub indicates a RAM user, customer indicates an Alibaba Cloud account, and AssumedRoleUser indicates a temporary role identity.</para>
                /// 
                /// <b>Example:</b>
                /// <para>sub</para>
                /// </summary>
                [NameInMap("accountType")]
                [Validation(Required=false)]
                public string AccountType { get; set; }

                /// <summary>
                /// <para>The display name in the user profile. This field may not be returned if the profile is unavailable.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Sample user</para>
                /// </summary>
                [NameInMap("displayName")]
                [Validation(Required=false)]
                public string DisplayName { get; set; }

                /// <summary>
                /// <para>The user ID of the project member.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1234567890123456</para>
                /// </summary>
                [NameInMap("id")]
                [Validation(Required=false)]
                public string Id { get; set; }

                /// <summary>
                /// <para>The name of the user in the project.</para>
                /// 
                /// <b>Example:</b>
                /// <para>RAM$example_account:example_user</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The project security level returned in the current list. If not set, 0 is returned.</para>
                /// 
                /// <b>Example:</b>
                /// <para>0</para>
                /// </summary>
                [NameInMap("securityLevel")]
                [Validation(Required=false)]
                public int? SecurityLevel { get; set; }

            }

            /// <summary>
            /// <para>The total number of members that meet the filter conditions.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("totalCount")]
            [Validation(Required=false)]
            public long? TotalCount { get; set; }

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
        /// <para>projectName cannot be empty</para>
        /// </summary>
        [NameInMap("errorMsg")]
        [Validation(Required=false)]
        public string ErrorMsg { get; set; }

        /// <summary>
        /// <para>The HTTP status code returned for an error response. The example indicates a parameter validation failure.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("httpCode")]
        [Validation(Required=false)]
        public int? HttpCode { get; set; }

        /// <summary>
        /// <para>The ID of the request. You can use the request ID to query logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

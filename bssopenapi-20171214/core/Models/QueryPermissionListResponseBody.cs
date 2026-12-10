// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20171214.Models
{
    public class QueryPermissionListResponseBody : TeaModel {
        /// <summary>
        /// <para>The status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Success</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response body.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public QueryPermissionListResponseBodyData Data { get; set; }
        public class QueryPermissionListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The effective period of the relationship. An empty value indicates that the relationship has not expired and therefore has no expiration time.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-03-06T15:12Z</para>
            /// </summary>
            [NameInMap("EndTime")]
            [Validation(Required=false)]
            public string EndTime { get; set; }

            /// <summary>
            /// <para>The ID of the master account.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1990699401005016</para>
            /// </summary>
            [NameInMap("MasterId")]
            [Validation(Required=false)]
            public long? MasterId { get; set; }

            /// <summary>
            /// <para>The ID of the member accounts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1851253838840762</para>
            /// </summary>
            [NameInMap("MemberId")]
            [Validation(Required=false)]
            public long? MemberId { get; set; }

            /// <summary>
            /// <para>The permission list.</para>
            /// </summary>
            [NameInMap("PermissionList")]
            [Validation(Required=false)]
            public List<QueryPermissionListResponseBodyDataPermissionList> PermissionList { get; set; }
            public class QueryPermissionListResponseBodyDataPermissionList : TeaModel {
                /// <summary>
                /// <para>The expiration time of the permission. An empty value indicates that the permission is currently active. The time follows the ISO 8601 standard format in UTC, such as 2016-05-23T12:00:00Z (which is 20:00:00 on May 23, 2016 in UTC+8).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2021-03-05T15:12Z</para>
                /// </summary>
                [NameInMap("EndTime")]
                [Validation(Required=false)]
                public string EndTime { get; set; }

                /// <summary>
                /// <para>The permission code.</para>
                /// 
                /// <b>Example:</b>
                /// <para>allow_synchronize_finance_identity</para>
                /// </summary>
                [NameInMap("PermissionCode")]
                [Validation(Required=false)]
                public string PermissionCode { get; set; }

                /// <summary>
                /// <para>The permission name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The master account allows the member account to share the credit identity of the master account</para>
                /// </summary>
                [NameInMap("PermissionName")]
                [Validation(Required=false)]
                public string PermissionName { get; set; }

                /// <summary>
                /// <para>The effective period of the permission. The time follows the ISO 8601 standard format in UTC, such as 2016-05-23T12:00:00Z (which is 20:00:00 on May 23, 2016 in UTC+8).</para>
                /// 
                /// <b>Example:</b>
                /// <para>2021-03-02T15:12Z</para>
                /// </summary>
                [NameInMap("StartTime")]
                [Validation(Required=false)]
                public string StartTime { get; set; }

            }

            /// <summary>
            /// <para>The relationship policy. Valid values: FinancialManagement (financial management) and FinancialTrusteeship (finance trusteeship).</para>
            /// 
            /// <b>Example:</b>
            /// <para>FinancialManagement</para>
            /// </summary>
            [NameInMap("RelationType")]
            [Validation(Required=false)]
            public string RelationType { get; set; }

            /// <summary>
            /// <para>The time when the relationship was established. The time follows the ISO 8601 standard format in UTC, such as 2016-05-23T12:00:00Z (which is 20:00:00 on May 23, 2016 in UTC+8).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-03-02T15:12Z</para>
            /// </summary>
            [NameInMap("SetupTime")]
            [Validation(Required=false)]
            public string SetupTime { get; set; }

            /// <summary>
            /// <para>The effective period of the relationship. The time follows the ISO 8601 standard format in UTC, such as 2016-05-23T12:00:00Z (which is 20:00:00 on May 23, 2016 in UTC+8).</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-03-02T15:12Z</para>
            /// </summary>
            [NameInMap("StartTime")]
            [Validation(Required=false)]
            public string StartTime { get; set; }

            /// <summary>
            /// <para>The relationship status. The value is an enumeration value of RelationshipStatusEnum.</para>
            /// 
            /// <b>Example:</b>
            /// <para>RELATED</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

        }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Successful!</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>F6E29451-A3CD-4705-806D-0112D08F5C49</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}

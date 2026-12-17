// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class IntelligenceListResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the access denial when the RAM user does not have the required permissions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The error code. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>200: OK.</description></item>
        /// <item><description>1109: System error.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The returned data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[]</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<IntelligenceListResponseBodyData> Data { get; set; }
        public class IntelligenceListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The Alibaba Cloud logon name of the customer that corresponds to the UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testdb_user</para>
            /// </summary>
            [NameInMap("AccountName")]
            [Validation(Required=false)]
            public string AccountName { get; set; }

            /// <summary>
            /// <para>The account relation type. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: Cloud relation.</description></item>
            /// <item><description>2: MaaS relation.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("BusinessRelationType")]
            [Validation(Required=false)]
            public int? BusinessRelationType { get; set; }

            /// <summary>
            /// <para>The customer name.</para>
            /// 
            /// <b>Example:</b>
            /// <para>XXXX Co., Ltd</para>
            /// </summary>
            [NameInMap("CustomerName")]
            [Validation(Required=false)]
            public string CustomerName { get; set; }

            /// <summary>
            /// <para>The names of the employees following up. Multiple names are separated by commas.</para>
            /// 
            /// <b>Example:</b>
            /// <para>abc</para>
            /// </summary>
            [NameInMap("EmployeeAccountName")]
            [Validation(Required=false)]
            public string EmployeeAccountName { get; set; }

            /// <summary>
            /// <para>The follow-up duration in business days. This value is calculated only when GroupStatus is 2. Otherwise, the value is null.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("FollowDays")]
            [Validation(Required=false)]
            public int? FollowDays { get; set; }

            /// <summary>
            /// <para>The time when the group was created.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2026-05-07 10:27:46</para>
            /// </summary>
            [NameInMap("GmtCreate")]
            [Validation(Required=false)]
            public string GmtCreate { get; set; }

            /// <summary>
            /// <para>The group ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>102927</para>
            /// </summary>
            [NameInMap("GroupId")]
            [Validation(Required=false)]
            public long? GroupId { get; set; }

            /// <summary>
            /// <para>The group status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description>1: Unprocessed.</description></item>
            /// <item><description>2: Following up.</description></item>
            /// <item><description>3: Not interested.</description></item>
            /// <item><description>4: Interested.</description></item>
            /// <item><description>5: Invalid.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("GroupStatus")]
            [Validation(Required=false)]
            public int? GroupStatus { get; set; }

            /// <summary>
            /// <para>The number of intelligence items in the group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("IntelligenceCount")]
            [Validation(Required=false)]
            public int? IntelligenceCount { get; set; }

            /// <summary>
            /// <para>The intelligence details in the group.</para>
            /// 
            /// <b>Example:</b>
            /// <para>[]</para>
            /// </summary>
            [NameInMap("IntelligenceList")]
            [Validation(Required=false)]
            public List<IntelligenceListResponseBodyDataIntelligenceList> IntelligenceList { get; set; }
            public class IntelligenceListResponseBodyDataIntelligenceList : TeaModel {
                /// <summary>
                /// <para>The account relation type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Cloud relation.</description></item>
                /// <item><description>2: MaaS relation.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("BusinessRelationType")]
                [Validation(Required=false)]
                public int? BusinessRelationType { get; set; }

                /// <summary>
                /// <para>The customer name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>XXX Co., Ltd</para>
                /// </summary>
                [NameInMap("CustomerName")]
                [Validation(Required=false)]
                public string CustomerName { get; set; }

                /// <summary>
                /// <para>The creation time.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2026-06-09 10:12:53</para>
                /// </summary>
                [NameInMap("GmtCreate")]
                [Validation(Required=false)]
                public string GmtCreate { get; set; }

                /// <summary>
                /// <para>The intelligence ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1819180</para>
                /// </summary>
                [NameInMap("Id")]
                [Validation(Required=false)]
                public long? Id { get; set; }

                /// <summary>
                /// <para>The original intelligence ID in the intelligence system.</para>
                /// </summary>
                [NameInMap("IntelligenceId")]
                [Validation(Required=false)]
                public string IntelligenceId { get; set; }

                /// <summary>
                /// <para>The intelligence name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Customers with insufficient MaaS-Qoder seats - Enterprise</para>
                /// </summary>
                [NameInMap("IntelligenceName")]
                [Validation(Required=false)]
                public string IntelligenceName { get; set; }

                /// <summary>
                /// <para>The intelligence status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Unprocessed.</description></item>
                /// <item><description>2: Following up.</description></item>
                /// <item><description>3: Not interested.</description></item>
                /// <item><description>4: Interested.</description></item>
                /// <item><description>5: Invalid.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("IntelligenceStatus")]
                [Validation(Required=false)]
                public int? IntelligenceStatus { get; set; }

                /// <summary>
                /// <para>The intelligence type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Customer.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("IntelligenceType")]
                [Validation(Required=false)]
                public int? IntelligenceType { get; set; }

                /// <summary>
                /// <para>The recommendation reason.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The customer has invoked the qwen3.8-max model in the last 7 days. Follow up on the MaaS opportunity for the customer</para>
                /// </summary>
                [NameInMap("RecommendReason")]
                [Validation(Required=false)]
                public string RecommendReason { get; set; }

                /// <summary>
                /// <para>The customer UID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1816896780933758</para>
                /// </summary>
                [NameInMap("Uid")]
                [Validation(Required=false)]
                public long? Uid { get; set; }

            }

            /// <summary>
            /// <para>The time of the latest intelligence item. This field is used for sorting the list.</para>
            /// </summary>
            [NameInMap("LatestIntelligenceTime")]
            [Validation(Required=false)]
            public string LatestIntelligenceTime { get; set; }

            /// <summary>
            /// <para>The partner PK.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1235461276521</para>
            /// </summary>
            [NameInMap("PartnerPk")]
            [Validation(Required=false)]
            public long? PartnerPk { get; set; }

            /// <summary>
            /// <para>The customer UID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1647668856741998</para>
            /// </summary>
            [NameInMap("Uid")]
            [Validation(Required=false)]
            public long? Uid { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        [NameInMap("Msg")]
        [Validation(Required=false)]
        public string Msg { get; set; }

        /// <summary>
        /// <para>The cursor for the next page. An empty value indicates that all data has been read.</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The pagination information of the legacy API.</para>
        /// </summary>
        [NameInMap("PageInfo")]
        [Validation(Required=false)]
        public IntelligenceListResponseBodyPageInfo PageInfo { get; set; }
        public class IntelligenceListResponseBodyPageInfo : TeaModel {
            /// <summary>
            /// <para>The current page number.</para>
            /// </summary>
            [NameInMap("Page")]
            [Validation(Required=false)]
            public int? Page { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public int? Total { get; set; }

        }

        /// <summary>
        /// <para>The current page number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNo")]
        [Validation(Required=false)]
        public int? PageNo { get; set; }

        /// <summary>
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>01A1570A-43FA-5120-844F-C1327E1392D8</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The total number of entries.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("Total")]
        [Validation(Required=false)]
        public int? Total { get; set; }

    }

}

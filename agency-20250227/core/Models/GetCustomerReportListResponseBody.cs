// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class GetCustomerReportListResponseBody : TeaModel {
        /// <summary>
        /// <para>The details of the RAM permission denial.</para>
        /// 
        /// <b>Example:</b>
        /// <para>None</para>
        /// </summary>
        [NameInMap("AccessDeniedDetail")]
        [Validation(Required=false)]
        public string AccessDeniedDetail { get; set; }

        /// <summary>
        /// <para>The result code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The paginated data.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetCustomerReportListResponseBodyData Data { get; set; }
        public class GetCustomerReportListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of records.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<GetCustomerReportListResponseBodyDataList> List { get; set; }
            public class GetCustomerReportListResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The application type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Customer registration.</description></item>
                /// <item><description>2: Multi-account association.</description></item>
                /// <item><description>3: QR code registration.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ApplyType")]
                [Validation(Required=false)]
                public int? ApplyType { get; set; }

                /// <summary>
                /// <para>The association time. The value is a millisecond timestamp.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1727789348000</para>
                /// </summary>
                [NameInMap("AssociationTime")]
                [Validation(Required=false)]
                public long? AssociationTime { get; set; }

                /// <summary>
                /// <para>The account association type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Cloud association.</description></item>
                /// <item><description>2: MaaS association.</description></item>
                /// <item><description>3: Cloud and MaaS association.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("BusinessRelationType")]
                [Validation(Required=false)]
                public int? BusinessRelationType { get; set; }

                /// <summary>
                /// <para>The customer account.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test_123</para>
                /// </summary>
                [NameInMap("CustomerAccount")]
                [Validation(Required=false)]
                public string CustomerAccount { get; set; }

                /// <summary>
                /// <para>The account ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>123456</para>
                /// </summary>
                [NameInMap("CustomerPk")]
                [Validation(Required=false)]
                public long? CustomerPk { get; set; }

                /// <summary>
                /// <para>The phone number used for filing.</para>
                /// 
                /// <b>Example:</b>
                /// <para>138****0000</para>
                /// </summary>
                [NameInMap("Phone")]
                [Validation(Required=false)]
                public string Phone { get; set; }

                /// <summary>
                /// <para>The name used for real-name verification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhang San</para>
                /// </summary>
                [NameInMap("RealName")]
                [Validation(Required=false)]
                public string RealName { get; set; }

                /// <summary>
                /// <para>The ID of the filing record.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10001</para>
                /// </summary>
                [NameInMap("RecordId")]
                [Validation(Required=false)]
                public long? RecordId { get; set; }

                /// <summary>
                /// <para>The registration time. The value is a millisecond timestamp.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1727789348000</para>
                /// </summary>
                [NameInMap("RegistrationTime")]
                [Validation(Required=false)]
                public long? RegistrationTime { get; set; }

                /// <summary>
                /// <para>The expiration time of the filing. The value is a millisecond timestamp. This parameter is empty for associated records.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1741008566000</para>
                /// </summary>
                [NameInMap("ReportInvalidTime")]
                [Validation(Required=false)]
                public long? ReportInvalidTime { get; set; }

                /// <summary>
                /// <para>The name of the registration.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhang San customer registration</para>
                /// </summary>
                [NameInMap("ReportName")]
                [Validation(Required=false)]
                public string ReportName { get; set; }

                /// <summary>
                /// <para>The registration status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Applied.</description></item>
                /// <item><description>2: Invalidated.</description></item>
                /// <item><description>3: Associated.</description></item>
                /// <item><description>4: Registered.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ReportStatus")]
                [Validation(Required=false)]
                public int? ReportStatus { get; set; }

                /// <summary>
                /// <para>The filing time. The value is a millisecond timestamp.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1727789348000</para>
                /// </summary>
                [NameInMap("ReportTime")]
                [Validation(Required=false)]
                public long? ReportTime { get; set; }

                /// <summary>
                /// <para>The registration type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Purely new (for cloud association or MaaS association).</description></item>
                /// <item><description>2: Public pool without consumption (for cloud association) or customer with an existing account (for MaaS association).</description></item>
                /// <item><description>3: Public pool with consumption (for cloud association).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("SceneType")]
                [Validation(Required=false)]
                public int? SceneType { get; set; }

                /// <summary>
                /// <para>The account of the submitter. This is the logon name of the Alibaba Cloud account or the RAM user account.</para>
                /// 
                /// <b>Example:</b>
                /// <para>test_123</para>
                /// </summary>
                [NameInMap("SubmittedByAccount")]
                [Validation(Required=false)]
                public string SubmittedByAccount { get; set; }

                /// <summary>
                /// <para>The name of the submitter. This is the name of the RAM user. This parameter is empty if the submission is made by using the partner&quot;s Alibaba Cloud account.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhang San</para>
                /// </summary>
                [NameInMap("SubmittedByName")]
                [Validation(Required=false)]
                public string SubmittedByName { get; set; }

            }

            /// <summary>
            /// <para>The page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("PageNum")]
            [Validation(Required=false)]
            public int? PageNum { get; set; }

            /// <summary>
            /// <para>The number of records per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("PageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of records.</para>
            /// 
            /// <b>Example:</b>
            /// <para>100</para>
            /// </summary>
            [NameInMap("Total")]
            [Validation(Required=false)]
            public long? Total { get; set; }

            /// <summary>
            /// <para>The total number of pages.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("TotalPages")]
            [Validation(Required=false)]
            public int? TotalPages { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code. This parameter is returned when permission verification fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>400</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2103a30617045934095083027d88c5</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}

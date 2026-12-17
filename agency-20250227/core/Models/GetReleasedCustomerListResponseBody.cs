// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class GetReleasedCustomerListResponseBody : TeaModel {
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
        public GetReleasedCustomerListResponseBodyData Data { get; set; }
        public class GetReleasedCustomerListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of records.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<GetReleasedCustomerListResponseBodyDataList> List { get; set; }
            public class GetReleasedCustomerListResponseBodyDataList : TeaModel {
                /// <summary>
                /// <para>The actual release time. The value is a millisecond timestamp.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1741008566000</para>
                /// </summary>
                [NameInMap("ActualReleaseDate")]
                [Validation(Required=false)]
                public long? ActualReleaseDate { get; set; }

                /// <summary>
                /// <para>The actual release reason. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>2: No consumption in 60 days.</description></item>
                /// <item><description>3: No consumption in the last 12 months.</description></item>
                /// <item><description>4: No consumption in 90 days.</description></item>
                /// <item><description>5: Consumption did not reach 10,000 CNY within 12 months after association.</description></item>
                /// <item><description>6: Distribution relationship unbound through a ticket.</description></item>
                /// <item><description>7: Customer account closed.</description></item>
                /// <item><description>10: MaaS association consumption did not meet the standard within 30 days.</description></item>
                /// <item><description>11: MaaS association consumption did not meet the standard within 60 days.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("ActualReleaseReason")]
                [Validation(Required=false)]
                public int? ActualReleaseReason { get; set; }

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
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("BusinessRelationType")]
                [Validation(Required=false)]
                public int? BusinessRelationType { get; set; }

                /// <summary>
                /// <para>The cash balance of the account. The value is a string with two decimal places.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000.00</para>
                /// </summary>
                [NameInMap("CashBalance")]
                [Validation(Required=false)]
                public string CashBalance { get; set; }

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
                /// <para>The customer classification at the time of release. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Domestic channel.</description></item>
                /// <item><description>2: Partner customer.</description></item>
                /// <item><description>3: Customer associated after public pool open registration.</description></item>
                /// <item><description>4: International customer.</description></item>
                /// <item><description>5: Domestic direct sales.</description></item>
                /// <item><description>6: Telesales.</description></item>
                /// <item><description>7: Other.</description></item>
                /// <item><description>8: Public pool.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("CustomerClassification")]
                [Validation(Required=false)]
                public string CustomerClassification { get; set; }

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
                /// <para>The transaction mode. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Domestic agency.</description></item>
                /// <item><description>2: Domestic payment on behalf.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("CustomerRebateType")]
                [Validation(Required=false)]
                public int? CustomerRebateType { get; set; }

                /// <summary>
                /// <para>The snapshot of the follow-up employee accounts. Multiple accounts are separated by commas.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678,87654321</para>
                /// </summary>
                [NameInMap("FollowUpAccountNames")]
                [Validation(Required=false)]
                public string FollowUpAccountNames { get; set; }

                /// <summary>
                /// <para>The payment delegation notification status. This parameter is empty for MaaS associations. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Not pushed.</description></item>
                /// <item><description>1: Pending effectiveness.</description></item>
                /// <item><description>2: Effective.</description></item>
                /// <item><description>3: Voided.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("PaymentNotificationStatus")]
                [Validation(Required=false)]
                public int? PaymentNotificationStatus { get; set; }

                /// <summary>
                /// <para>The pending invoice amount. The value is a string with two decimal places.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000.00</para>
                /// </summary>
                [NameInMap("PendingInvoiceAmount")]
                [Validation(Required=false)]
                public string PendingInvoiceAmount { get; set; }

                /// <summary>
                /// <para>The real-name verification name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Zhang San</para>
                /// </summary>
                [NameInMap("RealName")]
                [Validation(Required=false)]
                public string RealName { get; set; }

                /// <summary>
                /// <para>The report type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Purely new customer.</description></item>
                /// <item><description>2: Public pool without consumption.</description></item>
                /// <item><description>3: Opportunity report.</description></item>
                /// <item><description>4: Public pool with consumption.
                /// For MaaS associations, valid values are 1 (Purely new customer) and 2 (Existing account customer).</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("ReportType")]
                [Validation(Required=false)]
                public int? ReportType { get; set; }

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
            /// <para>50</para>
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
            /// <para>2</para>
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

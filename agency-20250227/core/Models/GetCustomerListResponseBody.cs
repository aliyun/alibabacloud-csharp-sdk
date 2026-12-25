// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class GetCustomerListResponseBody : TeaModel {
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
        public GetCustomerListResponseBodyData Data { get; set; }
        public class GetCustomerListResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The list of records.</para>
            /// </summary>
            [NameInMap("List")]
            [Validation(Required=false)]
            public List<GetCustomerListResponseBodyDataList> List { get; set; }
            public class GetCustomerListResponseBodyDataList : TeaModel {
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
                /// <item><description>2: MaaS association.
                /// For customers with both associations, two rows with the same UID may be returned.</description></item>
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
                /// <para>The consumption amount in the current month. The value is a string with two decimal places. This parameter is empty for non-cloud associations.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000.00</para>
                /// </summary>
                [NameInMap("CurrentMonthConsumptionAmount")]
                [Validation(Required=false)]
                public string CurrentMonthConsumptionAmount { get; set; }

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
                /// <para>The customer classification. This is mainly used to determine partner performance and commission calculations. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Domestic channel.</description></item>
                /// <item><description>2: Partner customer.</description></item>
                /// <item><description>3: Customer associated after public pool open reporting.</description></item>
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
                /// <para>The accounts of the staff members who follow up with the customer. Multiple accounts are separated by commas.</para>
                /// 
                /// <b>Example:</b>
                /// <para>12345678,87654321</para>
                /// </summary>
                [NameInMap("FollowUpAccountNames")]
                [Validation(Required=false)]
                public string FollowUpAccountNames { get; set; }

                /// <summary>
                /// <para>The global consumption tag. Valid values: top customer, key customer, mid-tier customer, and other customer. This parameter is empty for non-cloud associations.</para>
                /// 
                /// <b>Example:</b>
                /// <para>头部客户</para>
                /// </summary>
                [NameInMap("GlobalConsumptionTag")]
                [Validation(Required=false)]
                public string GlobalConsumptionTag { get; set; }

                /// <summary>
                /// <para>Specifies whether the customer is a new customer. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Not a new customer.</description></item>
                /// <item><description>1: New customer.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("IsNewCustomer")]
                [Validation(Required=false)]
                public int? IsNewCustomer { get; set; }

                /// <summary>
                /// <para>The MaaS consumption tag. Valid values: MaaS key customer and MaaS other customer. This parameter has a value only for MaaS associations.</para>
                /// 
                /// <b>Example:</b>
                /// <para>MaaS重点客户</para>
                /// </summary>
                [NameInMap("MaasConsumptionTag")]
                [Validation(Required=false)]
                public string MaasConsumptionTag { get; set; }

                /// <summary>
                /// <para>The pool type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Dynamic pool. Occupies a quota slot for the job. If the consumption target is met within 30 days after the partner and the customer associate, the customer is transferred to the locked pool and the quota slot is released.</description></item>
                /// <item><description>2: Locked pool. Has no quota limit. If the consumption target is not met for 60 consecutive days, the system will dissociate the customer through Automatic deactivation.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("MaasLibraryType")]
                [Validation(Required=false)]
                public int? MaasLibraryType { get; set; }

                /// <summary>
                /// <para>The payment-on-behalf notification status. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>0: Not pushed.</description></item>
                /// <item><description>1: Pending to take effect.</description></item>
                /// <item><description>2: In effect.</description></item>
                /// <item><description>3: Voided.
                /// This parameter is empty for MaaS associations.</description></item>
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
                /// <para>The planned release time. The value is a millisecond timestamp.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1741008566000</para>
                /// </summary>
                [NameInMap("PlanReleaseDate")]
                [Validation(Required=false)]
                public long? PlanReleaseDate { get; set; }

                /// <summary>
                /// <para>The reason for the planned release. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>2: No consumption for 60 days.</description></item>
                /// <item><description>3: No consumption in the last 12 months.</description></item>
                /// <item><description>4: No consumption for 90 days.</description></item>
                /// <item><description>5: Consumption did not reach 10,000 CNY within 12 months of association.</description></item>
                /// <item><description>6: Distribution relationship unbound through a ticket.</description></item>
                /// <item><description>7: Customer account closed.</description></item>
                /// <item><description>10: MaaS association consumption did not reach the standard within 30 days.</description></item>
                /// <item><description>11: MaaS association consumption did not reach the standard within 60 days.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("PlanReleaseReason")]
                [Validation(Required=false)]
                public int? PlanReleaseReason { get; set; }

                /// <summary>
                /// <para>The consumption amount in the previous month. The value is a string with two decimal places. This parameter is empty for non-cloud associations.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1000.00</para>
                /// </summary>
                [NameInMap("PreviousMonthConsumptionAmount")]
                [Validation(Required=false)]
                public string PreviousMonthConsumptionAmount { get; set; }

                /// <summary>
                /// <para>The real name used for identity verification.</para>
                /// 
                /// <b>Example:</b>
                /// <para>John Doe</para>
                /// </summary>
                [NameInMap("RealName")]
                [Validation(Required=false)]
                public string RealName { get; set; }

                /// <summary>
                /// <para>The report type. Valid values:</para>
                /// <list type="bullet">
                /// <item><description>1: Purely new.</description></item>
                /// <item><description>2: Public pool without consumption.</description></item>
                /// <item><description>3: Opportunity report.</description></item>
                /// <item><description>4: Public pool with consumption.
                /// For MaaS associations, valid values are:</description></item>
                /// <item><description>1: Purely new.</description></item>
                /// <item><description>2: Existing account customer.</description></item>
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

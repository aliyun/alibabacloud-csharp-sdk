// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class GetCustomerListShrinkRequest : TeaModel {
        /// <summary>
        /// <para>The account association type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>3: Cloud association only.</description></item>
        /// <item><description>4: MaaS association only.</description></item>
        /// <item><description>5: Dual association.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>3</para>
        /// </summary>
        [NameInMap("BusinessRelationType")]
        [Validation(Required=false)]
        public int? BusinessRelationType { get; set; }

        /// <summary>
        /// <para>The maximum cash balance of the account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("CashBalanceMax")]
        [Validation(Required=false)]
        public double? CashBalanceMax { get; set; }

        /// <summary>
        /// <para>The minimum cash balance of the account.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("CashBalanceMin")]
        [Validation(Required=false)]
        public double? CashBalanceMin { get; set; }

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
        /// <item><description>3: Customer associated after public pool open report.</description></item>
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
        /// <para>The account ID of the customer.</para>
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
        /// <para>The global consumption tags. Multiple values are supported. Pass the Chinese tags. Valid values: 头部客户, 重点客户, 腰部客户, and 其他客户.</para>
        /// </summary>
        [NameInMap("GlobalConsumptionTag")]
        [Validation(Required=false)]
        public string GlobalConsumptionTagShrink { get; set; }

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
        /// <para>The MaaS consumption tags. Multiple values are supported. Pass the Chinese tags. Valid values: MaaS重点 and MaaS其他.</para>
        /// </summary>
        [NameInMap("MaasConsumptionTag")]
        [Validation(Required=false)]
        public string MaasConsumptionTagShrink { get; set; }

        /// <summary>
        /// <para>The library to which you associate the MaaS customer. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Dynamic library. Occupies a capacity slot for job personnel. If the consumption reaches the standard within 30 days after you associate the customer, the customer is transferred to the locked library and the capacity slot is released.</description></item>
        /// <item><description>2: Locked library. Has no capacity limit. If the consumption fails to reach the standard for 60 consecutive days, the customer is automatically dissociated.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("MaasLibraryType")]
        [Validation(Required=false)]
        public int? MaasLibraryType { get; set; }

        /// <summary>
        /// <para>The page number. Pages start from 1. Default value: 1.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNum")]
        [Validation(Required=false)]
        public int? PageNum { get; set; }

        /// <summary>
        /// <para>The number of entries per page. Default value: 10. Maximum value: 20.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The notification status for payment on behalf. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Not pushed.</description></item>
        /// <item><description>1: Pending to take effect.</description></item>
        /// <item><description>2: In effect.</description></item>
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
        /// <para>The maximum pending invoice amount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1000</para>
        /// </summary>
        [NameInMap("PendingInvoiceAmountMax")]
        [Validation(Required=false)]
        public double? PendingInvoiceAmountMax { get; set; }

        /// <summary>
        /// <para>The minimum pending invoice amount.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("PendingInvoiceAmountMin")]
        [Validation(Required=false)]
        public double? PendingInvoiceAmountMin { get; set; }

        /// <summary>
        /// <para>The end time of the planned release. The value is a millisecond timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1741008566000</para>
        /// </summary>
        [NameInMap("PlanReleaseDateEnd")]
        [Validation(Required=false)]
        public long? PlanReleaseDateEnd { get; set; }

        /// <summary>
        /// <para>The start time of the planned release. The value is a millisecond timestamp and cannot be later than the end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1727789348000</para>
        /// </summary>
        [NameInMap("PlanReleaseDateStart")]
        [Validation(Required=false)]
        public long? PlanReleaseDateStart { get; set; }

        /// <summary>
        /// <para>The planned release reason. Valid values:</para>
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
        /// <para>The real-name authentication name.</para>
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
        /// For MaaS associations, the valid values are:</description></item>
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

}

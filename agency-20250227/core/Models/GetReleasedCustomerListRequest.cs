// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Agency20250227.Models
{
    public class GetReleasedCustomerListRequest : TeaModel {
        /// <summary>
        /// <para>The end time of the actual release. The value is a millisecond timestamp.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1741008566000</para>
        /// </summary>
        [NameInMap("ActualReleaseDateEnd")]
        [Validation(Required=false)]
        public long? ActualReleaseDateEnd { get; set; }

        /// <summary>
        /// <para>The start time of the actual release. The value is a millisecond timestamp and cannot be later than the end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1727789348000</para>
        /// </summary>
        [NameInMap("ActualReleaseDateStart")]
        [Validation(Required=false)]
        public long? ActualReleaseDateStart { get; set; }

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
        /// <para>The customer classification. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>1: Domestic channel.</description></item>
        /// <item><description>2: Partner customer.</description></item>
        /// <item><description>3: Associated customer after public pool open report.</description></item>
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
        /// <para>The account ID, which is the customer UID.</para>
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
        /// <para>The number of entries per page. Default value: 50. Maximum value: 100.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>50</para>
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

}

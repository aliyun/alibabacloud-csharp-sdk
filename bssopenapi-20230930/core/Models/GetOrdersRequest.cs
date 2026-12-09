// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class GetOrdersRequest : TeaModel {
        /// <summary>
        /// <para>The end of the time range during which the orders were created. By default, orders created within the last hour are queried. Specify the time in the YYYY-MM-ddTHH:mm:ssZ format. The time must be in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2016-05-23T12:00:00Z</para>
        /// </summary>
        [NameInMap("CreateTimeEnd")]
        [Validation(Required=false)]
        public string CreateTimeEnd { get; set; }

        /// <summary>
        /// <para>The start of the time range during which the orders were created. By default, orders created within the last hour are queried. Specify the time in the YYYY-MM-ddTHH:mm:ssZ format. The time must be in UTC.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2016-05-23T13:00:00Z</para>
        /// </summary>
        [NameInMap("CreateTimeStart")]
        [Validation(Required=false)]
        public string CreateTimeStart { get; set; }

        /// <summary>
        /// <para>The UID of the member accounts in an enterprise multi-account architecture. If this scenario does not apply, you do not need to specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1779628988149763</para>
        /// </summary>
        [NameInMap("MemberUid")]
        [Validation(Required=false)]
        public long? MemberUid { get; set; }

        /// <summary>
        /// <para>The order type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>New: New purchase.</description></item>
        /// <item><description>Renew: Renewal.</description></item>
        /// <item><description>Upgrade: Upgrade.</description></item>
        /// <item><description>TempUpgrade: Temporary upgrade.</description></item>
        /// <item><description>Downgrade: Downgrade.</description></item>
        /// <item><description>Refund: Refund.</description></item>
        /// <item><description>Convert: Billing method conversion.</description></item>
        /// <item><description>ResizeDisk: Disk resizing.</description></item>
        /// <item><description>CompensatoryRenew: Compensatory renewal.</description></item>
        /// <item><description>IncreaseUpgrade: Bandwidth upgrade.</description></item>
        /// <item><description>Exchange: Exchange.</description></item>
        /// <item><description>ChangeOperatingSystem: Operating system replacement.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>New</para>
        /// </summary>
        [NameInMap("OrderType")]
        [Validation(Required=false)]
        public string OrderType { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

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
        /// <para>The number of entries per page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The payment status. For non-refund orders, valid values:</para>
        /// <list type="bullet">
        /// <item><description>Unpaid: Unpaid.</description></item>
        /// <item><description>Paid: Paid.</description></item>
        /// <item><description>Cancelled: Cancelled.</description></item>
        /// </list>
        /// <remarks>
        /// <para>For refund orders, this parameter can be set to NULL.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>Paid</para>
        /// </summary>
        [NameInMap("PaymentStatus")]
        [Validation(Required=false)]
        public string PaymentStatus { get; set; }

        /// <summary>
        /// <para>The product code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rds</para>
        /// </summary>
        [NameInMap("ProductCode")]
        [Validation(Required=false)]
        public string ProductCode { get; set; }

        /// <summary>
        /// <para>The product type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>rds</para>
        /// </summary>
        [NameInMap("ProductType")]
        [Validation(Required=false)]
        public string ProductType { get; set; }

        /// <summary>
        /// <para>The subscription type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Subscription: Subscription.</description></item>
        /// <item><description>PayAsYouGo: Pay-as-you-go.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Subscription</para>
        /// </summary>
        [NameInMap("SubscriptionType")]
        [Validation(Required=false)]
        public string SubscriptionType { get; set; }

    }

}

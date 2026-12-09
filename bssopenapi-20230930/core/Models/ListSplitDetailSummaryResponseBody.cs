// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListSplitDetailSummaryResponseBody : TeaModel {
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryResponseBodyData> Data { get; set; }
        public class ListSplitDetailSummaryResponseBodyData : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AmountAfterDiscount")]
            [Validation(Required=false)]
            public string AmountAfterDiscount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AmountAfterSubscriptionDeduction")]
            [Validation(Required=false)]
            public string AmountAfterSubscriptionDeduction { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("BillingDate")]
            [Validation(Required=false)]
            public string BillingDate { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>instance_type</para>
            /// </summary>
            [NameInMap("BillingItemCode")]
            [Validation(Required=false)]
            public string BillingItemCode { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>实例规格</para>
            /// </summary>
            [NameInMap("BillingItemName")]
            [Validation(Required=false)]
            public string BillingItemName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2025-08</para>
            /// </summary>
            [NameInMap("BillingMonth")]
            [Validation(Required=false)]
            public string BillingMonth { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ChargeDuration")]
            [Validation(Required=false)]
            public string ChargeDuration { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>小时</para>
            /// </summary>
            [NameInMap("ChargeDurationUnit")]
            [Validation(Required=false)]
            public string ChargeDurationUnit { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("CommodityCode")]
            [Validation(Required=false)]
            public string CommodityCode { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>云服务器ECS-按量付费</para>
            /// </summary>
            [NameInMap("CommodityName")]
            [Validation(Required=false)]
            public string CommodityName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>后付费</para>
            /// </summary>
            [NameInMap("ConsumeType")]
            [Validation(Required=false)]
            public string ConsumeType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>{&quot;业务线&quot;:&quot;零售&quot;}</para>
            /// </summary>
            [NameInMap("CostCategories")]
            [Validation(Required=false)]
            public string CostCategories { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>研发部</para>
            /// </summary>
            [NameInMap("CostCenter")]
            [Validation(Required=false)]
            public string CostCenter { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("CouponDeductionAmount")]
            [Validation(Required=false)]
            public string CouponDeductionAmount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>CNY</para>
            /// </summary>
            [NameInMap("Currency")]
            [Validation(Required=false)]
            public string Currency { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("DiscountAmount")]
            [Validation(Required=false)]
            public string DiscountAmount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("GrossAmount")]
            [Validation(Required=false)]
            public string GrossAmount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>i-example001</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ecs.g6.xlarge</para>
            /// </summary>
            [NameInMap("InstanceSpec")]
            [Validation(Required=false)]
            public string InstanceSpec { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>203.0.113.10</para>
            /// </summary>
            [NameInMap("InternetIp")]
            [Validation(Required=false)]
            public string InternetIp { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>10.0.0.10</para>
            /// </summary>
            [NameInMap("IntranetIp")]
            [Validation(Required=false)]
            public string IntranetIp { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>example-line-001</para>
            /// </summary>
            [NameInMap("LineItemId")]
            [Validation(Required=false)]
            public string LineItemId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>云资源按量费用</para>
            /// </summary>
            [NameInMap("LineItemType")]
            [Validation(Required=false)]
            public string LineItemType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ListPrice")]
            [Validation(Required=false)]
            public string ListPrice { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>元/台/小时</para>
            /// </summary>
            [NameInMap("ListPriceUnit")]
            [Validation(Required=false)]
            public string ListPriceUnit { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("PayableAmount")]
            [Validation(Required=false)]
            public string PayableAmount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>云服务器 ECS</para>
            /// </summary>
            [NameInMap("ProductName")]
            [Validation(Required=false)]
            public string ProductName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>4 vCPU 16 GiB</para>
            /// </summary>
            [NameInMap("PurchaseConfiguration")]
            [Validation(Required=false)]
            public string PurchaseConfiguration { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>华东2（上海）</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionCode")]
            [Validation(Required=false)]
            public string RegionCode { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>生产环境</para>
            /// </summary>
            [NameInMap("ResourceGroup")]
            [Validation(Required=false)]
            public string ResourceGroup { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>i-example001</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>web-prod-01</para>
            /// </summary>
            [NameInMap("ResourceName")]
            [Validation(Required=false)]
            public string ResourceName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para><a href="mailto:owner@example.com">owner@example.com</a></para>
            /// </summary>
            [NameInMap("ResourceOwnerAccount")]
            [Validation(Required=false)]
            public string ResourceOwnerAccount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1000000000000002</para>
            /// </summary>
            [NameInMap("ResourceOwnerAccountId")]
            [Validation(Required=false)]
            public string ResourceOwnerAccountId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para><a href="mailto:purchase@example.com">purchase@example.com</a></para>
            /// </summary>
            [NameInMap("ResourcePurchaseAccount")]
            [Validation(Required=false)]
            public string ResourcePurchaseAccount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1000000000000001</para>
            /// </summary>
            [NameInMap("ResourcePurchaseAccountId")]
            [Validation(Required=false)]
            public string ResourcePurchaseAccountId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>{&quot;department&quot;:&quot;研发&quot;}</para>
            /// </summary>
            [NameInMap("ResourceTag")]
            [Validation(Required=false)]
            public string ResourceTag { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>阿里云计算有限公司</para>
            /// </summary>
            [NameInMap("ServiceEntity")]
            [Validation(Required=false)]
            public string ServiceEntity { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>example-bucket</para>
            /// </summary>
            [NameInMap("SplitItemId")]
            [Validation(Required=false)]
            public string SplitItemId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>example-bucket</para>
            /// </summary>
            [NameInMap("SplitItemName")]
            [Validation(Required=false)]
            public string SplitItemName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SubscriptionDeductAmount")]
            [Validation(Required=false)]
            public string SubscriptionDeductAmount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("SubscriptionDeductGrossAmount")]
            [Validation(Required=false)]
            public string SubscriptionDeductGrossAmount { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Usage")]
            [Validation(Required=false)]
            public string Usage { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>台</para>
            /// </summary>
            [NameInMap("UsageUnit")]
            [Validation(Required=false)]
            public string UsageUnit { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>上海可用区 B</para>
            /// </summary>
            [NameInMap("Zone")]
            [Validation(Required=false)]
            public string Zone { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>example-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

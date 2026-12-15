// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListSplitDetailSummaryResponseBody : TeaModel {
        /// <summary>
        /// <para>The split bill summary records on the current page. Each record corresponds to a split bill summary result at the selected daily or monthly granularity.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListSplitDetailSummaryResponseBodyData> Data { get; set; }
        public class ListSplitDetailSummaryResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The amount after discount. The amount after deducting the subscription-covered portion and bill discounts, which still includes the portion that can be offset by coupons.
            /// Amount after discount (AmountAfterDiscount) = Gross amount (GrossAmount) - Subscription deducted gross amount (SubscriptionDeductGrossAmount) - Discount amount (DiscountAmount).</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AmountAfterDiscount")]
            [Validation(Required=false)]
            public string AmountAfterDiscount { get; set; }

            /// <summary>
            /// <para>The amount after subscription deduction. The remaining pay-as-you-go costs after deducting the gross amount of the subscription-covered portion from the total gross amount.
            /// Amount after subscription deduction (AmountAfterSubscriptionDeduction) = Gross amount (GrossAmount) - Subscription deducted gross amount (SubscriptionDeductGrossAmount).
            /// In the example, the 5 CNY pay-as-you-go costs are fully covered by the savings plan, leaving 0 CNY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AmountAfterSubscriptionDeduction")]
            [Validation(Required=false)]
            public string AmountAfterSubscriptionDeduction { get; set; }

            /// <summary>
            /// <para>The billing date. The date when the customer incurred consumption by using cloud products. For daily summaries, this value is returned in the yyyy-MM-dd format. For example, August 6, 2025 is returned as 2025-08-06.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("BillingDate")]
            [Validation(Required=false)]
            public string BillingDate { get; set; }

            /// <summary>
            /// <para>The billing item code. Identifies the specific item within a commodity that incurred the cost. In the new version of bills, the billing item code for the instance type of the ecs commodity is instance_type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>instance_type</para>
            /// </summary>
            [NameInMap("BillingItemCode")]
            [Validation(Required=false)]
            public string BillingItemCode { get; set; }

            /// <summary>
            /// <para>The billing item name. Indicates the specific charge item to which this cloud resource cost belongs, such as the instance type of ECS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Instance type</para>
            /// </summary>
            [NameInMap("BillingItemName")]
            [Validation(Required=false)]
            public string BillingItemName { get; set; }

            /// <summary>
            /// <para>The billing month. The month to which the bill belongs as listed in the contract. The API returns this value in the yyyy-MM format. For example, August 2025 is returned as 2025-08.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-08</para>
            /// </summary>
            [NameInMap("BillingMonth")]
            [Validation(Required=false)]
            public string BillingMonth { get; set; }

            /// <summary>
            /// <para>The charge duration. The duration used for billing when purchasing or using a cloud product. If benefits such as reserved instances are used to offset the duration, the billed duration is equal to the original duration minus the offset duration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ChargeDuration")]
            [Validation(Required=false)]
            public string ChargeDuration { get; set; }

            /// <summary>
            /// <para>The charge duration unit. Used to interpret the value of ChargeDuration. For example, 1 hour corresponds to the value 1 and the unit Hour.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Hour</para>
            /// </summary>
            [NameInMap("ChargeDurationUnit")]
            [Validation(Required=false)]
            public string ChargeDurationUnit { get; set; }

            /// <summary>
            /// <para>The commodity code. Identifies a specific commodity sold under a cloud product. For example, the Elastic Compute Service product also includes the snapshot commodity with the code snapshot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("CommodityCode")]
            [Validation(Required=false)]
            public string CommodityCode { get; set; }

            /// <summary>
            /// <para>The commodity name. The name of the commodity sold, corresponding to CommodityCode. For example, when the commodity code is snapshot, the commodity name is snapshot.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Elastic Computing Service server - Pay-as-you-go</para>
            /// </summary>
            [NameInMap("CommodityName")]
            [Validation(Required=false)]
            public string CommodityName { get; set; }

            /// <summary>
            /// <para>The transaction type. Subscription orders can correspond to new purchases, renewals, downgrades, upgrades, unsubscriptions, or exchanges. Pay-as-you-go corresponds to postpayment. Increases or decreases to historical bills correspond to adjustments. Installment services can correspond to fixed-fee installments.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Postpayment</para>
            /// </summary>
            [NameInMap("ConsumeType")]
            [Validation(Required=false)]
            public string ConsumeType { get; set; }

            /// <summary>
            /// <para>The cost category. Records the name and value of the cost category that this cost hits, returned as a string. The example indicates that this cost is classified under the &quot;Business line&quot; category as &quot;Retail&quot;.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;Business line&quot;:&quot;Retail&quot;}</para>
            /// </summary>
            [NameInMap("CostCategories")]
            [Validation(Required=false)]
            public string CostCategories { get; set; }

            /// <summary>
            /// <para>The financial unit. A cost classification unit maintained by the customer that can be used to aggregate split bill costs by department or project.</para>
            /// 
            /// <b>Example:</b>
            /// <para>R&amp;D Department</para>
            /// </summary>
            [NameInMap("CostCenter")]
            [Validation(Required=false)]
            public string CostCenter { get; set; }

            /// <summary>
            /// <para>The coupon deduction amount. The amount offset by coupons for this bill. This amount cannot be used for invoicing.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("CouponDeductionAmount")]
            [Validation(Required=false)]
            public string CouponDeductionAmount { get; set; }

            /// <summary>
            /// <para>The currency. The currency used for the list price. CNY indicates Chinese Yuan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CNY</para>
            /// </summary>
            [NameInMap("Currency")]
            [Validation(Required=false)]
            public string Currency { get; set; }

            /// <summary>
            /// <para>The discount amount. The total amount of discounts enjoyed by this bill, including website discounts and contract discounts. The coupon deduction amount is separately listed in CouponDeductionAmount.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("DiscountAmount")]
            [Validation(Required=false)]
            public string DiscountAmount { get; set; }

            /// <summary>
            /// <para>The gross amount. The total cost calculated based on the list price of the resource configuration selected by the customer. In the savings plan example in the documentation, 5 instances run for 1 hour each, and the list price is 1 CNY per instance per hour, resulting in a total gross amount of 5 CNY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("GrossAmount")]
            [Validation(Required=false)]
            public string GrossAmount { get; set; }

            /// <summary>
            /// <para>The instance ID (billing granularity). The cloud product aggregates costs based on this object. The billing granularity varies across products. If the billing object is inconsistent with the resource granularity managed by the enterprise, costs can be further aggregated by attached resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-example001</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The instance specification. Indicates the cloud resource specification corresponding to this billing item. For example, ecs.g6.xlarge is an instance type of ECS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs.g6.xlarge</para>
            /// </summary>
            [NameInMap("InstanceSpec")]
            [Validation(Required=false)]
            public string InstanceSpec { get; set; }

            /// <summary>
            /// <para>The public IP address. The public IP address of the cloud resource corresponding to the bill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>203.0.113.10</para>
            /// </summary>
            [NameInMap("InternetIp")]
            [Validation(Required=false)]
            public string InternetIp { get; set; }

            /// <summary>
            /// <para>The private IP address. The private IP address of the cloud resource corresponding to the bill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10.0.0.10</para>
            /// </summary>
            [NameInMap("IntranetIp")]
            [Validation(Required=false)]
            public string IntranetIp { get; set; }

            /// <summary>
            /// <para>The split bill summary record ID. Used to identify a record in the current daily or monthly summary results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-line-001</para>
            /// </summary>
            [NameInMap("LineItemId")]
            [Validation(Required=false)]
            public string LineItemId { get; set; }

            /// <summary>
            /// <para>The line item type. Indicates the cause of the cost. Subscription prepaid costs are incurred when paying for subscription, resource plan, or savings plan orders. Subscription postpaid costs correspond to the postpaid portion of a subscription. Subscription unsubscription costs correspond to refunds for unsubscriptions. Pay-as-you-go costs for cloud resources are incurred based on the actual usage within a billing cycle. Other types include adjustment costs, rounding costs, guaranteed minimum and capped maximum costs, and commission costs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Pay-as-you-go costs for cloud resources</para>
            /// </summary>
            [NameInMap("LineItemType")]
            [Validation(Required=false)]
            public string LineItemType { get; set; }

            /// <summary>
            /// <para>The list price. The list unit price applicable to the commodity billing item. For example, when ECS is priced by instance and by hour, this field indicates the list unit price per instance per hour.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ListPrice")]
            [Validation(Required=false)]
            public string ListPrice { get; set; }

            /// <summary>
            /// <para>The price unit. The pricing unit of the list price, corresponding to the usage and duration units of the billing item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CNY/Instance/Hour</para>
            /// </summary>
            [NameInMap("ListPriceUnit")]
            [Validation(Required=false)]
            public string ListPriceUnit { get; set; }

            /// <summary>
            /// <para>&lt;props=&quot;china&quot;&gt;The payable amount (tax-inclusive): The actual amount payable by the user after enjoying subscription deductions, discounts, and coupon deductions.
            /// Payable amount = Gross amount (GrossAmount) - Subscription deducted gross amount (SubscriptionDeductGrossAmount) - Discount amount (DiscountAmount) - Coupon deduction amount (CouponDeductionAmount).
            /// &lt;props=&quot;intl&quot;&gt;The payable amount: The actual amount payable by the user after enjoying subscription deductions, discounts, and coupon deductions. Taxes are listed separately as an independent line item type, so the payable amount in a single bill line is tax-exclusive.
            /// Payable amount = Gross amount (GrossAmount) - Subscription deducted gross amount (SubscriptionDeductGrossAmount) - Discount amount (DiscountAmount) - Coupon deduction amount (CouponDeductionAmount).</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("PayableAmount")]
            [Validation(Required=false)]
            public string PayableAmount { get; set; }

            /// <summary>
            /// <para>The product code. Identifies the Alibaba Cloud product that incurred the cost. Under a product, costs can also be verified by specific commodity and billing item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            /// <summary>
            /// <para>The product name. The name of the cloud product corresponding to ProductCode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Elastic Compute Service</para>
            /// </summary>
            [NameInMap("ProductName")]
            [Validation(Required=false)]
            public string ProductName { get; set; }

            /// <summary>
            /// <para>The purchase configuration. Describes the configuration adopted for the current billing item, such as the vCPU and memory combination corresponding to the instance type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>4 vCPU 16 GiB</para>
            /// </summary>
            [NameInMap("PurchaseConfiguration")]
            [Validation(Required=false)]
            public string PurchaseConfiguration { get; set; }

            /// <summary>
            /// <para>The region. The region selected when placing an order for a product deployed across regions, corresponding to RegionCode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China (Shanghai)</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The region code. The standard code of the logical region to which the cloud resource belongs. For example, cn-beijing indicates China (Beijing), and cn-shanghai indicates China (Shanghai).</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionCode")]
            [Validation(Required=false)]
            public string RegionCode { get; set; }

            /// <summary>
            /// <para>The resource group. The group specified by the customer for the cloud resource in the Resource Management console.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Production environment</para>
            /// </summary>
            [NameInMap("ResourceGroup")]
            [Validation(Required=false)]
            public string ResourceGroup { get; set; }

            /// <summary>
            /// <para>The resource ID. The identifier used to uniquely identify the resource in the cloud product, allowing customers to verify costs by actual cloud resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-example001</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The resource name. The name set by the customer for the cloud resource, which can be used to identify the resource in the bill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>web-prod-01</para>
            /// </summary>
            [NameInMap("ResourceName")]
            [Validation(Required=false)]
            public string ResourceName { get; set; }

            /// <summary>
            /// <para>The resource ownership account. The name of the account that actually uses the cloud resource instance, corresponding to ResourceOwnerAccountId.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:owner@example.com">owner@example.com</a></para>
            /// </summary>
            [NameInMap("ResourceOwnerAccount")]
            [Validation(Required=false)]
            public string ResourceOwnerAccount { get; set; }

            /// <summary>
            /// <para>The ID of the resource ownership account. The identity of the account that actually uses the cloud resource instance, which can be different from the ID of the account that purchased the instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000000000000002</para>
            /// </summary>
            [NameInMap("ResourceOwnerAccountId")]
            [Validation(Required=false)]
            public string ResourceOwnerAccountId { get; set; }

            /// <summary>
            /// <para>The account that purchased the resource. The name of the Alibaba Cloud account that purchased the cloud resource instance, corresponding to ResourcePurchaseAccountId.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:purchase@example.com">purchase@example.com</a></para>
            /// </summary>
            [NameInMap("ResourcePurchaseAccount")]
            [Validation(Required=false)]
            public string ResourcePurchaseAccount { get; set; }

            /// <summary>
            /// <para>The ID of the account that purchased the resource. Identifies the Alibaba Cloud account that purchased the cloud resource instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1000000000000001</para>
            /// </summary>
            [NameInMap("ResourcePurchaseAccountId")]
            [Validation(Required=false)]
            public string ResourcePurchaseAccountId { get; set; }

            /// <summary>
            /// <para>The resource tag. The key-value pair added by the customer to the cloud resource. In the example, the tag key is department and the tag value is R&amp;D.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;department&quot;:&quot;R&amp;D&quot;}</para>
            /// </summary>
            [NameInMap("ResourceTag")]
            [Validation(Required=false)]
            public string ResourceTag { get; set; }

            /// <summary>
            /// <para>The service entity. The company that provides the product or service listed in the bill. The service entity may vary for different products.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Alibaba Cloud Computing Ltd</para>
            /// </summary>
            [NameInMap("ServiceEntity")]
            [Validation(Required=false)]
            public string ServiceEntity { get; set; }

            /// <summary>
            /// <para>The ID of the attached resource. The identity of the specific object to which the cost is split. When bills are split by OSS bucket, this field returns the identity of the corresponding bucket. When bills are split by elastic IP address (EIP) under an Internet Shared Bandwidth, this field returns the identity of the corresponding EIP.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-bucket</para>
            /// </summary>
            [NameInMap("SplitItemId")]
            [Validation(Required=false)]
            public string SplitItemId { get; set; }

            /// <summary>
            /// <para>The name of the attached resource. The name of the specific object to which this cost is split. For example, when Object Storage Service (OSS) splits bills by bucket, this field returns the name of the corresponding bucket.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-bucket</para>
            /// </summary>
            [NameInMap("SplitItemName")]
            [Validation(Required=false)]
            public string SplitItemName { get; set; }

            /// <summary>
            /// <para>The subscription deducted amount. The committed spend actually consumed by the savings plan to cover pay-as-you-go costs. In the example, the 5 CNY list price is offset at a 40% rate, consuming 2 CNY of the committed spend.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SubscriptionDeductAmount")]
            [Validation(Required=false)]
            public string SubscriptionDeductAmount { get; set; }

            /// <summary>
            /// <para>The subscription deducted gross amount. The pay-as-you-go resource costs covered by the savings plan are valued at the list price. In the documentation example, 5 instances run for 1 hour each, and the list price is 1 CNY per instance per hour, resulting in a total deducted gross amount of 5 CNY.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("SubscriptionDeductGrossAmount")]
            [Validation(Required=false)]
            public string SubscriptionDeductGrossAmount { get; set; }

            /// <summary>
            /// <para>The usage. The actual quantity entered into the billing formula after purchasing or using a cloud product. When resource plans or free quotas are used to offset the usage, the billed usage is equal to the original usage minus the offset usage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Usage")]
            [Validation(Required=false)]
            public string Usage { get; set; }

            /// <summary>
            /// <para>The usage unit. Used to interpret the value of Usage. The specific unit varies depending on the billing item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Instance</para>
            /// </summary>
            [NameInMap("UsageUnit")]
            [Validation(Required=false)]
            public string UsageUnit { get; set; }

            /// <summary>
            /// <para>The zone. The specific zone within the region where the cloud resource is deployed.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Shanghai Zone B</para>
            /// </summary>
            [NameInMap("Zone")]
            [Validation(Required=false)]
            public string Zone { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of records returned per page for this query.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination cursor for the next page. An empty value indicates that the last page has been reached.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example-next-token</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The unique identifier for this API request. You can provide this value when troubleshooting issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>00000000-0000-4000-8000-000000000001</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}

// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20230930.Models
{
    public class ListConsumeDetailSummaryResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of consumption bill summary records on the current page. An empty list is returned if no matching records are found within the query scope.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListConsumeDetailSummaryResponseBodyData> Data { get; set; }
        public class ListConsumeDetailSummaryResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The amount after discount. The amount after deducting the portion covered by the savings plan and the bill discounts. This amount still includes the portion that can be deducted by coupons.</para>
            /// <para>Amount after discount (AmountAfterDiscount) = Gross amount (GrossAmount) - Gross amount deducted by the savings plan (SubscriptionDeductGrossAmount) - Discount amount (DiscountAmount).</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AmountAfterDiscount")]
            [Validation(Required=false)]
            public string AmountAfterDiscount { get; set; }

            /// <summary>
            /// <para>The amount after savings plan deduction. The remaining pay-as-you-go fees after deducting the list price of the portion covered by the savings plan from the gross amount.</para>
            /// <para>Amount after savings plan deduction (AmountAfterSubscriptionDeduction) = Gross amount (GrossAmount) - Gross amount deducted by the savings plan (SubscriptionDeductGrossAmount).</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("AmountAfterSubscriptionDeduction")]
            [Validation(Required=false)]
            public string AmountAfterSubscriptionDeduction { get; set; }

            /// <summary>
            /// <para>The billing date. The date when the user incurred consumption by using the cloud product. The API uses the YYYY-MM-DD format. This field may be empty when summarized by month.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-08-06</para>
            /// </summary>
            [NameInMap("BillingDate")]
            [Validation(Required=false)]
            public string BillingDate { get; set; }

            /// <summary>
            /// <para>The billing formula. Describes how the list price of this record is calculated. The specific formula depends on the billing item.</para>
            /// 
            /// <b>Example:</b>
            /// <para>List price × Usage × Duration</para>
            /// </summary>
            [NameInMap("BillingFormula")]
            [Validation(Required=false)]
            public string BillingFormula { get; set; }

            /// <summary>
            /// <para>The billing item code, which identifies the billing item to which this cloud resource fee belongs. An example is the billing item code for the ECS instance type in the new bill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>instance_type</para>
            /// </summary>
            [NameInMap("BillingItemCode")]
            [Validation(Required=false)]
            public string BillingItemCode { get; set; }

            /// <summary>
            /// <para>The billing item name, which is the name of the billing item to which this cloud resource fee belongs in the bill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Instance type</para>
            /// </summary>
            [NameInMap("BillingItemName")]
            [Validation(Required=false)]
            public string BillingItemName { get; set; }

            /// <summary>
            /// <para>The billing month. Corresponds to the billing month listed in the contract. The API uses the YYYY-MM format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2025-08</para>
            /// </summary>
            [NameInMap("BillingMonth")]
            [Validation(Required=false)]
            public string BillingMonth { get; set; }

            /// <summary>
            /// <para>The duration. The duration involved in billing when purchasing or using the cloud product. If duration deduction occurs, the value is the duration before deduction minus the deducted duration. This field has a value only when the billing formula includes duration.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ChargeDuration")]
            [Validation(Required=false)]
            public string ChargeDuration { get; set; }

            /// <summary>
            /// <para>The duration unit, which indicates the time unit used to measure ChargeDuration, such as hours or days.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Hour</para>
            /// </summary>
            [NameInMap("ChargeDurationUnit")]
            [Validation(Required=false)]
            public string ChargeDurationUnit { get; set; }

            /// <summary>
            /// <para>The commodity code, used to uniquely identify the specific commodity sold under the cloud product.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("CommodityCode")]
            [Validation(Required=false)]
            public string CommodityCode { get; set; }

            /// <summary>
            /// <para>The commodity name, which is the specific commodity name corresponding to CommodityCode under the cloud product.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Elastic Compute Service (Pay-as-you-go)</para>
            /// </summary>
            [NameInMap("CommodityName")]
            [Validation(Required=false)]
            public string CommodityName { get; set; }

            /// <summary>
            /// <para>The transaction type. Indicates the transaction that generated the bill, including new purchase, renewal, downgrade, upgrade, unsubscription, exchange, fixed-fee installment, pay-as-you-go, and adjustment. For example, the transaction type for pay-as-you-go products is pay-as-you-go, and a subscription order that is refunded after payment corresponds to unsubscription.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Pay-as-you-go</para>
            /// </summary>
            [NameInMap("ConsumeType")]
            [Validation(Required=false)]
            public string ConsumeType { get; set; }

            /// <summary>
            /// <para>The coupon deduction amount. The amount deducted by using coupons in the bill. This portion of the amount cannot be invoiced.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("CouponDeductionAmount")]
            [Validation(Required=false)]
            public string CouponDeductionAmount { get; set; }

            /// <summary>
            /// <para>The pricing currency. The currency used for the list price. For example, CNY indicates Chinese Yuan.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CNY</para>
            /// </summary>
            [NameInMap("Currency")]
            [Validation(Required=false)]
            public string Currency { get; set; }

            /// <summary>
            /// <para>The discount amount. The total amount of discounts enjoyed by this bill, including official website discounts and contract discounts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("DiscountAmount")]
            [Validation(Required=false)]
            public string DiscountAmount { get; set; }

            /// <summary>
            /// <para>The gross amount. The total amount calculated based on the list price, according to the resource configuration selected by the user and the corresponding billing formula.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("GrossAmount")]
            [Validation(Required=false)]
            public string GrossAmount { get; set; }

            /// <summary>
            /// <para>The instance ID (billing granularity). Identifies the instance used by the cloud product to collect and aggregate fees. The billing granularity varies by product. If it is inconsistent with the resource management granularity, fees must be split to reconcile based on actual resources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-example001</para>
            /// </summary>
            [NameInMap("InstanceId")]
            [Validation(Required=false)]
            public string InstanceId { get; set; }

            /// <summary>
            /// <para>The resource name. The custom name set by the user for the cloud resource, which is displayed as Resource Name in the bill details.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example-resource</para>
            /// </summary>
            [NameInMap("InstanceName")]
            [Validation(Required=false)]
            public string InstanceName { get; set; }

            /// <summary>
            /// <para>The specification. Describes the specification corresponding to the billing item in the bill, such as the instance type of ECS.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs.g6.xlarge</para>
            /// </summary>
            [NameInMap("InstanceSpec")]
            [Validation(Required=false)]
            public string InstanceSpec { get; set; }

            /// <summary>
            /// <para>The bill line item ID, used to identify the record in this summary. For examples, refer to the truncated format of the bill detail ID in the Help Center. The actual value is subject to the API response.</para>
            /// 
            /// <b>Example:</b>
            /// <para>202508_0103v1_001_0c89...</para>
            /// </summary>
            [NameInMap("LineItemId")]
            [Validation(Required=false)]
            public string LineItemId { get; set; }

            /// <summary>
            /// <para>The fee type. Indicates the cause of the fee. For example, subscription prepaid fees correspond to the subscription payment made when placing an order, subscription postpaid fees correspond to the postpaid portion of a subscription, and subscription unsubscription fees correspond to refunds. Pay-as-you-go fees for cloud resources are generated based on actual usage within the billing cycle. Adjustment fees, rounding fees, minimum commitment and capping fees, and commission fees correspond to bill adjustments, settlement differences, contract agreements, and platform commissions, respectively.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Pay-as-you-go fee for cloud resources</para>
            /// </summary>
            [NameInMap("LineItemType")]
            [Validation(Required=false)]
            public string LineItemType { get; set; }

            /// <summary>
            /// <para>The list price. The list unit price of the commodity, priced according to the price unit specified by ListPriceUnit.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("ListPrice")]
            [Validation(Required=false)]
            public string ListPrice { get; set; }

            /// <summary>
            /// <para>The price unit. Describes the unit used to price the list price. For example, CNY/instance/hour indicates the list price for running one instance for one hour.</para>
            /// 
            /// <b>Example:</b>
            /// <para>CNY/instance/hour</para>
            /// </summary>
            [NameInMap("ListPriceUnit")]
            [Validation(Required=false)]
            public string ListPriceUnit { get; set; }

            /// <summary>
            /// <para>&lt;props=&quot;china&quot;&gt;The payable amount (tax-inclusive): the actual amount payable by the user after enjoying savings plan deductions, discounts, and coupon deductions.</para>
            /// <para>Payable amount = Gross amount (GrossAmount) - Gross amount deducted by the savings plan (SubscriptionDeductGrossAmount) - Discount amount (DiscountAmount) - Coupon deduction amount (CouponDeductionAmount).
            /// &lt;props=&quot;intl&quot;&gt;The payable amount: the actual amount payable by the user after enjoying savings plan deductions, discounts, and coupon deductions. Taxes are listed separately as an independent fee type, so the payable amount in a single bill line is tax-exclusive.</para>
            /// <para>Payable amount = Gross amount (GrossAmount) - Gross amount deducted by the savings plan (SubscriptionDeductGrossAmount) - Discount amount (DiscountAmount) - Coupon deduction amount (CouponDeductionAmount).</para>
            /// 
            /// <b>Example:</b>
            /// <para>0</para>
            /// </summary>
            [NameInMap("PayableAmount")]
            [Validation(Required=false)]
            public string PayableAmount { get; set; }

            /// <summary>
            /// <para>The product code, used to uniquely identify the Alibaba Cloud product to which the fee belongs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ecs</para>
            /// </summary>
            [NameInMap("ProductCode")]
            [Validation(Required=false)]
            public string ProductCode { get; set; }

            /// <summary>
            /// <para>The product name, which is the name of the cloud product corresponding to ProductCode in the bill.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Elastic Compute Service</para>
            /// </summary>
            [NameInMap("ProductName")]
            [Validation(Required=false)]
            public string ProductName { get; set; }

            /// <summary>
            /// <para>The purchase configuration. Describes the configuration adopted when this billing item is billed, such as the selected instance type.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Instance type: ecs.g6.xlarge</para>
            /// </summary>
            [NameInMap("PurchaseConfiguration")]
            [Validation(Required=false)]
            public string PurchaseConfiguration { get; set; }

            /// <summary>
            /// <para>The region. For products deployed by region, this indicates the region selected when placing the order.</para>
            /// 
            /// <b>Example:</b>
            /// <para>China (Shanghai)</para>
            /// </summary>
            [NameInMap("Region")]
            [Validation(Required=false)]
            public string Region { get; set; }

            /// <summary>
            /// <para>The region code. The code of the logical region where the cloud resource is located. For example, the code for Beijing is cn-beijing, and the code for Shanghai is cn-shanghai.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-shanghai</para>
            /// </summary>
            [NameInMap("RegionCode")]
            [Validation(Required=false)]
            public string RegionCode { get; set; }

            /// <summary>
            /// <para>The resource ID. The unique identity that the cloud product or service will allocate during resource allocation for a specific resource, used to locate the actually used resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para>i-example001</para>
            /// </summary>
            [NameInMap("ResourceId")]
            [Validation(Required=false)]
            public string ResourceId { get; set; }

            /// <summary>
            /// <para>The resource ownership account. The name of the account that actually uses the resource instance, which may be different from the account that purchased the resource.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:owner@example.com">owner@example.com</a></para>
            /// </summary>
            [NameInMap("ResourceOwnerAccount")]
            [Validation(Required=false)]
            public string ResourceOwnerAccount { get; set; }

            /// <summary>
            /// <para>The resource ownership account ID. The identity of the account that actually uses the resource instance. The purchaser and the user can be different accounts.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123457</para>
            /// </summary>
            [NameInMap("ResourceOwnerAccountId")]
            [Validation(Required=false)]
            public string ResourceOwnerAccountId { get; set; }

            /// <summary>
            /// <para>The account that purchased the resource. The name of the Alibaba Cloud account used to purchase the resource instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="mailto:buyer@example.com">buyer@example.com</a></para>
            /// </summary>
            [NameInMap("ResourcePurchaseAccount")]
            [Validation(Required=false)]
            public string ResourcePurchaseAccount { get; set; }

            /// <summary>
            /// <para>The ID of the account that purchased the resource. Identifies the Alibaba Cloud account that purchased the resource instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1234567890123456</para>
            /// </summary>
            [NameInMap("ResourcePurchaseAccountId")]
            [Validation(Required=false)]
            public string ResourcePurchaseAccountId { get; set; }

            /// <summary>
            /// <para>The service entity. The name of the company that provides the cloud product or service. Different products may be provided by different companies.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Alibaba Cloud Computing Ltd</para>
            /// </summary>
            [NameInMap("ServiceEntity")]
            [Validation(Required=false)]
            public string ServiceEntity { get; set; }

            /// <summary>
            /// <para>The savings plan deduction amount. The committed amount actually consumed by the savings plan to cover this pay-as-you-go fee, calculated based on the savings plan discount.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2</para>
            /// </summary>
            [NameInMap("SubscriptionDeductAmount")]
            [Validation(Required=false)]
            public string SubscriptionDeductAmount { get; set; }

            /// <summary>
            /// <para>The gross amount deducted by the savings plan. The amount of pay-as-you-go resource fees covered by the savings plan, converted based on the original list price of the resources.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("SubscriptionDeductGrossAmount")]
            [Validation(Required=false)]
            public string SubscriptionDeductGrossAmount { get; set; }

            /// <summary>
            /// <para>The usage. The actual quantity involved in billing after purchasing or using the cloud product. If usage is deducted by using a resource plan or free quota, the value is the usage before deduction minus the deducted usage.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("Usage")]
            [Validation(Required=false)]
            public string Usage { get; set; }

            /// <summary>
            /// <para>The usage unit, which indicates the unit of measurement used for Usage. For example, when measured by the number of instances, the unit is instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Instance</para>
            /// </summary>
            [NameInMap("UsageUnit")]
            [Validation(Required=false)]
            public string UsageUnit { get; set; }

        }

        /// <summary>
        /// <para>The maximum number of records per page for this query. The actual number of returned records is determined by the number of elements in Data.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("MaxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The starting token for the next page. If a non-empty value is returned, pass it to the next request. An empty value indicates that the last page has been reached.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJwYWdlIjoyfQ==</para>
        /// </summary>
        [NameInMap("NextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The request ID for this API call. You can provide this ID when troubleshooting issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345678-1234-4ABC-8DEF-1234567890AB</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
